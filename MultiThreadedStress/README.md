<!-- The Singularity Workshop moniker -->
# MultiThreadedStress — measuring FSM_API concurrency

This project is a bounded experiment for one question: **what happens when independent FSM_API processing groups are updated concurrently, rather than having one thread update a shared group?**

It is not yet proof that FSM_API is thread-safe or that every part of the API can be called concurrently. The current string-backed API stores its processing groups, buckets, instances, tick counts, and deferred modifications in shared static structures. Its source comments say the registry should be accessed from a single designated update thread. This experiment deliberately tests concurrent updates of already-created, independent groups to find out whether that boundary is real in practice.

## Run it

Requires the .NET 10 SDK (the repository pins SDK `10.0.100`) and internet access on first package restore.

```powershell
dotnet run --project MultiThreadedStress/MultiThreadedStress.csproj --configuration Release
```

The default run is intentionally bounded: a worker count capped at eight, a maximum parallelism bounded by worker count and logical CPU count, 2,000 measured updates per worker, 2,000 warm-up updates per worker, and three measured trials. It writes `multithreaded_stress.csv` to the current working directory.

Tune a run explicitly:

```powershell
dotnet run --project MultiThreadedStress/MultiThreadedStress.csproj --configuration Release -- --workers 4 --concurrency 2 --iterations 10000 --warmup-iterations 1000 --trials 5
```

`--workers` controls the number of independent worker contexts/groups. `--concurrency` sets `Parallel.For`'s `MaxDegreeOfParallelism` for the parallel scenarios; it is an upper bound, not a promise that exactly that many threads will run simultaneously. `--warmup-iterations` independently controls the per-worker warm-up workload. Use `--help` to see accepted bounds. The maximums protect against accidentally launching an unbounded machine-saturating experiment; increase them deliberately when testing a known machine.

## What is compared

- **SerialSharedGroup:** one host thread calls `FSM_API.Interaction.Update` repeatedly for one group containing all worker instances.
- **ConcurrentIndependentGroups:** each worker owns a separate processing group and instance, and worker tasks call `Update(group)` concurrently. All definitions and instances are created before timing; no structural changes are made during measured updates.
- **ParallelControlIndependentCounters:** a non-FSM control that runs the same payload in parallel against worker-local counters. This helps separate general task/payload cost from FSM_API update cost.
- **ParallelControlSharedCounter:** a non-FSM contention control in which all workers increment one shared `long` using `Interlocked.Increment`. This measures a deliberately synchronized shared-state workload; it is not an FSM_API test.

The FSM callbacks and independent control execute the same payload: increment a per-worker integer, convert it to a string, and perform a small branch. The shared-counter control isolates atomic contention and intentionally does not perform the string conversion. Keep those workload differences in mind when comparing timings. After each FSM scenario, the runner removes its processing group in a `finally` block using the published FSM_API 1.0.13 `RemoveProcessingGroup` contract; the call runs after all measured worker updates have stopped, and releases the scenario's definitions and instances before the next trial.

Each measured trial records setup time separately from update time, elapsed time, callback throughput, process-wide allocated-byte delta, expected and observed callback counts, per-worker callback counts (or the shared-counter aggregate), any captured task-execution error, correctness, runtime, OS, logical processor count, .NET version, build configuration, source ref, source commit, worker count, maximum parallelism, measured iterations, and warm-up iterations. Warm-up is excluded from the CSV. The summary reports medians; compare only on the same machine and runtime.

## Capture a repeatable GitHub-hosted run

For an initial set of comparable numbers without needing to run locally:

1. Open the repository's **Actions** tab.
2. Select **MultiThreadedStress Benchmark**.
3. Choose **Run workflow** on the `development` branch.
4. The workflow runs a fixed total of 40,000 callbacks at worker counts 1, 2, 4, and 8 (iterations per worker are adjusted to keep total work constant); maximum parallelism is explicitly set equal to the worker count.
5. Warm-up is explicitly fixed at 2,000 iterations per worker, and measured trials default to 7 (allowed range 1–25).
6. When complete, download the four `multithreaded-stress-<run-id>-workers-<worker-count>` artifacts. Each contains that worker-count's raw `multithreaded_stress.csv` and console summary.

The workflow runs on GitHub-hosted `ubuntu-24.04`, so treat results as a baseline for that hosted environment, not as your PC's performance. Keep worker count, total work, runtime, and OS the same when comparing runs. The regular CI correctness smoke test is deliberately tiny (2 workers, 100 iterations, 1 trial) and is **not** a performance benchmark. These measurements help us discover bottlenecks and scaling shape; they are not yet statistically rigorous BenchmarkDotNet results, and shared-host load can affect timings.

## Latest observed fixed-workload run

The latest completed matrix is [MultiThreadedStress Benchmark #16](https://github.com/TrentBest/SimpleDemos/actions/runs/48458662816), against source commit [`f307ffb3`](https://github.com/TrentBest/SimpleDemos/commit/f307ffb3709624c51b92988252657c4d6ffd6e24). All four worker-count jobs built, ran seven measured trials for all four scenarios, passed the aggregate and per-worker correctness gates, and uploaded raw CSV/log artifacts. The same implementation passed [SimpleDemos CI #106](https://github.com/TrentBest/SimpleDemos/actions/runs/48458669071), including the solution build and bounded smoke test.

| Workers / max parallelism | Serial shared-group median | Concurrent independent-groups median |
|---:|---:|---:|
| 1 | 40.17 ms | 40.80 ms |
| 2 | 16.93 ms | 16.46 ms |
| 4 | 18.51 ms | 19.15 ms |
| 8 | 9.94 ms | 13.34 ms |

Environment: GitHub-hosted Ubuntu 24.04.5 LTS, .NET 10.0.16, Release, four logical processors, 40,000 callbacks per scenario per measured trial, 2,000 warm-up iterations per worker, seven measured trials, and maximum parallelism explicitly set equal to worker count. The 2-worker concurrent sample was slightly faster; the 1-, 4-, and 8-worker samples were slower. This is mixed scaling, not a consistent speedup. `MaxDegreeOfParallelism` is an upper bound rather than a guarantee of the number of simultaneously running threads. The source ref and commit, build configuration, worker count, max parallelism, warm-up/iteration counts, and per-worker callback evidence are now included in each CSV row. This is one hosted-machine observation, not a universal performance conclusion or evidence that FSM_API supports concurrent update calls.


## Reading the evidence correctly

1. **Correctness first.** The aggregate callback count and every worker's expected callback count must match. This catches a worker that misses or duplicates work even when another worker's excess count would otherwise cancel it in the aggregate. The shared-counter control reports its one aggregate counter separately. A failed gate is a result, not a number to average away.
2. **Concurrency second.** Independent groups are the first probe. A successful run is evidence for that workload and environment only; it is not a blanket thread-safety guarantee.
3. **Frame dependencies define the parallel boundary.** If an operation consumes data produced earlier in the current frame, that dependency must remain on the same sequential execution path unless an explicit dependency/synchronization boundary guarantees the producer has completed before the consumer runs. Do not parallelize frame-dependent work merely because its callbacks can be dispatched to separate workers. Logical independence is a correctness property; speedup is a separate measurement.
4. **Contention still matters.** Independent paths may compete for CPU time, cache lines, locks, memory allocation, or other shared resources. A worker-count slowdown is useful evidence to investigate, but it does not by itself prove a data dependency or identify the contended resource.
5. **Performance third.** Throughput and allocations are observations, not portable promises. Repeat runs and retain the raw CSV.
6. **Keep API limitations visible.** Exceptions escaping `Parallel.For` are captured in the `ExecutionError` CSV column and fail the correctness gate. FSM_API catches some callback exceptions internally; this runner does not yet expose every internal API error counter. A passing count gate therefore does not prove the absence of all internal errors.
7. **No unsafe structural mutation.** This first runner does not create, destroy, or modify definitions/instances while update tasks are running. That is a separate stress axis and should not be mixed into the first result.

## Next experiments

- Run on different core counts and record the same CSV metadata.
- Add duration-based runs if they answer a distinct question; measured work is currently iteration-count based and warm-up is independently configurable.
- Add FSM_API internal-error observability where the public API permits it; task exceptions escaping `Parallel.For` are now captured in each trial's CSV row.
- Add a deliberate shared-group concurrent-update probe as a separately labelled, potentially unsafe experiment; do not confuse it with the independent-group path.
- Add repeated create/destroy stress scenarios after checking the API's supported lifecycle semantics; each current FSM trial already cleans up its processing groups after execution.
- Compare the string-backed and integer-backed APIs when the integer path is ready, keeping work equivalence and timing boundaries identical.
- Add CI correctness smoke tests with small bounded inputs. CI timing is not a performance baseline.

No NuGet package is published by this project, and its default run does not attempt to saturate the host.

---

<p align="center">
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <strong>The Singularity Workshop</strong>
</p>
