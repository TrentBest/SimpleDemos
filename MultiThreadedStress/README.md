<!-- The Singularity Workshop moniker -->
# MultiThreadedStress — measuring FSM_API concurrency

This project is a bounded experiment for one question: **what happens when independent FSM_API processing groups are updated concurrently, rather than having one thread update a shared group?**

It is not yet proof that FSM_API is thread-safe or that every part of the API can be called concurrently. The current string-backed API stores its processing groups, buckets, instances, tick counts, and deferred modifications in shared static structures. Its source comments say the registry should be accessed from a single designated update thread. This experiment deliberately tests concurrent updates of already-created, independent groups to find out whether that boundary is real in practice.

## Run it

Requires the .NET 10 SDK (the repository pins SDK `10.0.100`) and internet access on first package restore.

```powershell
dotnet run --project MultiThreadedStress/MultiThreadedStress.csproj --configuration Release
```

The default run is intentionally bounded: a worker count capped at eight, a maximum parallelism bounded by worker count and logical CPU count, 2,000 measured updates per worker, 2,000 warm-up updates per worker, 100 serial lifecycle cycles, and three measured trials. It writes `multithreaded_stress.csv` to the current working directory.

Tune a run explicitly:

```powershell
dotnet run --project MultiThreadedStress/MultiThreadedStress.csproj --configuration Release -- --workers 4 --concurrency 2 --iterations 10000 --warmup-iterations 1000 --lifecycle-cycles 250 --trials 5
```

`--workers` controls the number of independent worker contexts/groups. `--concurrency` sets `Parallel.For`'s `MaxDegreeOfParallelism` for the non-FSM parallel controls only; all FSM_API updates remain serialized on the designated owner thread. It is an upper bound, not a promise that exactly that many threads will run simultaneously. `--warmup-iterations` independently controls the per-worker warm-up workload. `--lifecycle-cycles` controls the separate serial create → enter → update → exit → destroy workload (default 100). Use `--help` to see accepted bounds. The maximums protect against accidentally launching an unbounded machine-saturating experiment; increase them deliberately when testing a known machine.

## What is compared

- **SerialSharedGroup:** one host thread calls `FSM_API.Interaction.Update` repeatedly for one group containing all worker instances.
- **SerialIndependentGroups:** each worker owns a separate processing group and instance; one designated update-owner thread ticks each group sequentially in a stable loop. All definitions and instances are created before timing; no structural changes are made during measured updates. This measures the overhead of separate groups, not parallel FSM execution.
- **RepeatedCreateDestroy:** each cycle creates a fresh context, group, and definition; creates one instance; updates it until the condition-driven `Active` → `Completed` transition occurs; ticks again to invoke the target state's deferred `OnEnter`; then removes the group. Numeric columns verify initial enter, active exit, state-transition entry, and completed-state exit counts. `RemoveProcessingGroup` invalidates the context, so it is discarded after every cycle.
- **ParallelControlIndependentCounters:** a non-FSM control that runs the same payload in parallel against worker-local counters. This helps separate general task/payload cost from FSM_API update cost.
- **ParallelControlSharedCounter:** a non-FSM contention control in which all workers increment one shared `long` using `Interlocked.Increment`. This measures a deliberately synchronized shared-state workload; it is not an FSM_API test.

The FSM callbacks and independent control execute the same payload: increment a per-worker integer, convert it to a string, and perform a small branch. The shared-counter control isolates atomic contention and intentionally does not perform the string conversion. Keep those workload differences in mind when comparing timings. After each FSM scenario, the runner removes its processing group in a `finally` block using the published FSM_API 1.0.13 `RemoveProcessingGroup` contract; the call runs after all measured worker updates have stopped, and releases the scenario's definitions and instances before the next trial.

Each measured trial records setup time separately from its measured workload, elapsed time, callback throughput, process-wide allocated-byte delta, expected and observed callback counts, per-worker callback counts (or the shared-counter aggregate), numeric lifecycle enter/exit and state-transition counts, the failure/cancellation cleanup self-test result, escaped task exceptions, `FSM_API.Error.OnInternalApiError` diagnostic, error, and performance-warning counts/messages, correctness, runtime, OS, logical processor count, .NET version, build configuration, source ref, source commit, worker count, maximum parallelism, measured iterations, warm-up iterations, and lifecycle cycles. Warm-up is excluded from the CSV. Unexpected API error diagnostics or failed callback/lifecycle counts fail correctness. Normal `newly registered` notifications are retained as `INFO` events (the API currently supplies a synthetic exception for these). FSM_API update-tick threshold notices are retained as `WARNING` performance observations; they do not fail callback correctness, but their count is reported beside each passing timing summary. Other event messages are classified as unexpected `ERROR` and fail the gate. The CSV preserves failed observations with `PerformanceEligible=false`; the summary suppresses timing aggregates for a scenario unless every measured trial passes. Passing scenarios report minimum, median, and maximum elapsed time and throughput.

## Capture a repeatable GitHub-hosted run

For an initial set of comparable numbers without needing to run locally:

1. Open the repository's **Actions** tab.
2. Select **MultiThreadedStress Benchmark**.
3. Choose **Run workflow** on the `development` branch.
4. The workflow runs a fixed total of 40,000 callbacks at worker counts 1, 2, 4, and 8 (iterations per worker are adjusted to keep total work constant). FSM_API update calls remain serial; maximum parallelism is explicitly set equal to worker count for the non-FSM parallel controls only.
5. Warm-up is explicitly fixed at 2,000 iterations per worker, and measured trials default to 7 (allowed range 1–25).
6. When complete, download the four `multithreaded-stress-<run-id>-workers-<worker-count>` artifacts. Each contains that worker-count's raw `multithreaded_stress.csv` and console summary. With five scenarios and seven trials, the CSV has 35 measured rows per worker-count job.

The workflow runs on GitHub-hosted `ubuntu-24.04`, so treat results as a baseline for that hosted environment, not as your PC's performance. Keep worker count, total work, runtime, and OS the same when comparing runs. The regular CI correctness smoke test is deliberately tiny (2 workers, 100 iterations, 1 trial, and the bounded default 100 lifecycle cycles); it also runs injected-failure and cancellation cleanup self-tests and is **not** a performance benchmark. These measurements help us discover bottlenecks and scaling shape; they are not yet statistically rigorous BenchmarkDotNet results, and shared-host load can affect timings.

## Latest supported fixed-workload run

The latest completed matrix is [MultiThreadedStress Benchmark #35](https://github.com/TrentBest/SimpleDemos/actions/runs/48486672804), against exact source commit [`0649c344`](https://github.com/TrentBest/SimpleDemos/commit/0649c344b352b4129eba8ba58449c27519804ca0). All four worker-count jobs completed seven measured trials across five scenarios. Each artifact contains 35 measured rows and 35 columns. Every row passed correctness, marked `CleanupSelfTestsPassed=true`, and was timing-eligible. There were zero unexpected API errors; one 9 ms update-tick threshold warning (5 ms threshold) was retained in the four-worker shared-group trial 6.

The lifecycle scenario runs 500 cycles per trial. Its explicit numeric evidence columns each recorded 500 initial-state enters, 500 active-state exits, 500 condition-driven `Active` → `Completed` transitions, and 500 completed-state exits. The runner performs the second update tick because FSM_API defers the target state's `OnEnter` until that next tick, and it asserts `CurrentState == "Completed"`. Two preflight cleanup self-tests also passed: an injected expected exception and a canceled non-FSM `Parallel.For` workload both stop/join their work before removing a live FSM group, then verify `OnExit` and context invalidation.

| Workers | Shared-group serial median | Independent-groups serial median | Independent-group delta | Lifecycle median (500 cycles) |
|---:|---:|---:|---:|---:|
| 1 | 30.62 ms | 29.22 ms | 4.6% faster | 2.57 ms |
| 2 | 18.69 ms | 28.60 ms | 53.0% slower | 3.27 ms |
| 4 | 15.70 ms | 35.61 ms | 126.8% slower | 2.88 ms |
| 8 | 10.72 ms | 28.46 ms | 165.5% slower | 3.20 ms |

**Interpretation:** both FSM scenarios run sequentially on the one designated FSM_API update-owner thread. `SerialIndependentGroups` ticks each independent group in turn; the table measures group/update-call overhead versus ticking all instances in one shared group, not FSM parallel scaling. `--concurrency` applies only to the two non-FSM parallel controls. This is a bounded GitHub-hosted Ubuntu 24.04.5 LTS / .NET 10.0.16 / Release observation on four logical processors, with 40,000 callbacks per scenario per measured trial, 2,000 warm-up iterations per worker, 500 lifecycle cycles, and seven measured trials. It is not a portable performance promise.

An earlier [run #28](https://github.com/TrentBest/SimpleDemos/actions/runs/48485328038) directly called FSM_API `Update(group)` concurrently from multiple workers. That was outside FSM_API's documented single-update-owner registry contract and is retained only as a historical adversarial stress observation—not a supported scenario, baseline, or recommendation. The current runner does not make concurrent FSM_API update calls.

Download the raw CSV and console summary from each matrix artifact:
- 1 worker: [artifact 16372393256](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16372393256)
- 2 workers: [artifact 16373147461](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16373147461)
- 4 workers: [artifact 16371993991](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16371993991)
- 8 workers: [artifact 16372058933](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16372058933)

Exact-head [SimpleDemos CI #118](https://github.com/TrentBest/SimpleDemos/actions/runs/48486672813) passed the full solution build and bounded correctness smoke test. The historical four-scenario [run #16](https://github.com/TrentBest/SimpleDemos/actions/runs/48458662816) is superseded.

## Reading the evidence correctly

1. **Correctness first.** The aggregate callback count and every worker's expected callback count must match. This catches a worker that misses or duplicates work even when another worker's excess count would otherwise cancel it in the aggregate. The shared-counter control reports its one aggregate counter separately. A failed gate is a result, not a number to average away.
2. **FSM ownership first.** FSM_API's central registry is confined to one designated update-owner thread. Both FSM scenarios therefore call `Update(group)` sequentially on that owner thread. Parallelism is exercised only by the non-FSM worker-local and shared-counter controls. Run #28 is a historical adversarial test outside this contract, not supported usage.
3. **Frame dependencies define the parallel boundary.** If an operation consumes data produced earlier in the current frame, that dependency must remain on the same sequential execution path unless an explicit dependency/synchronization boundary guarantees the producer has completed before the consumer runs. Do not parallelize frame-dependent work merely because its callbacks can be dispatched to separate workers. Logical independence is a correctness property; speedup is a separate measurement.
4. **Contention still matters.** Independent paths may compete for CPU time, cache lines, locks, memory allocation, or other shared resources. A worker-count slowdown is useful evidence to investigate, but it does not by itself prove a data dependency or identify the contended resource.
5. **Performance third.** Throughput and allocations are observations, not portable promises. Repeat runs and retain the raw CSV.
6. **Keep API limitations visible.** Exceptions escaping `Parallel.For` are captured in `ExecutionError`. The runner also subscribes to the public `FSM_API.Error.OnInternalApiError` event and records its messages/exceptions. Normal `newly registered` notices are informational, and API update-tick threshold notices are performance warnings. Only unexpected API error messages fail the scenario's correctness gate; warning counts remain visible in the raw CSV and timing summary. This observes diagnostics emitted through that event, not every possible internal condition or every mutable error registry.
7. **Keep lifecycle separate from parallel ticking.** `RepeatedCreateDestroy` performs structural changes serially, between updates, and verifies enter/update/exit callbacks. The serialized independent-group scenario still creates all groups and instances before timing and does not mutate structure while update tasks run.

## Next experiments

- Run on different core counts and record the same CSV metadata.
- Add duration-based runs if they answer a distinct question; measured work is currently iteration-count based and warm-up is independently configurable.
- Extend diagnostics coverage only if FSM_API exposes additional stable public observability; do not read its mutable internal error dictionaries concurrently.
- Do not run direct concurrent FSM_API `Update(group)` calls under the current single-owner contract. Revisit only if FSM_API publishes a changed, testable concurrency contract.
- Compare lifecycle behavior on additional supported runtimes and worker-independent configurations; the current lifecycle probe is serial by design.
- Compare the string-backed and integer-backed APIs when the integer path is ready, keeping work equivalence and timing boundaries identical.
- Add CI correctness smoke tests with small bounded inputs. CI timing is not a performance baseline.

No NuGet package is published by this project, and its default run does not attempt to saturate the host.

---

<p align="center">
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <strong>The Singularity Workshop</strong>
</p>
