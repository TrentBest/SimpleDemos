<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

<p align="center">
  <strong>Focused demonstrations. Real implementations. Evidence with boundaries.</strong><br/>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API/">NuGet</a> ·
  <a href="https://github.com/TrentBest">The Singularity Workshop</a>
</p>

---

# SimpleDemos: The Workshop Demonstration Gallery

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/SimpleDemos/actions/workflows/sith-policy.yml)

SimpleDemos is the Workshop's evidence-led proving ground: focused demonstrations that connect a visitor question to an owning implementation, a reproducible observation, and an explicit limit. It is a gallery and test harness—not a replacement for the domain repositories or a bundle of eight hosted applications. The [Gauntlet front door](site/index.html) is the visitor index; this README remains the technical entry point for the original executable samples and their reproducible proofs.
<p align="center">
  <img src="docs/assets/fox-dog-number-line.svg" alt="Animated fox walking along a number line, spotting a sleeping sheepdog, jumping over it, and turning around to repeat." width="100%" />
</p>

**[Interactive fox-and-sheepdog playground source](docs/fox-and-sheepdog.html)** — clone the repo and open this HTML file in a browser to arm the distraction, tune behavior parameters, and watch the cartoon dust cloud, ghost, and tombstone sequence. GitHub displays the HTML source rather than running it in the README. For now, the browser playground is an explicitly modeled illustration; it does **not** execute the C# FSM_API assembly. The console project below does use the published FSM_API NuGet package.

**[Interactive visual primitive playground](docs/visual-primitives.html)** — clone the repo and open this HTML file in a browser to explore the drawing-side visual-test progression: one point, many points (up to 10,000), connected points, one line, and many lines. Change counts, colours, sizes, and position spread. GitHub shows the HTML source rather than running it in the README. This SVG browser experiment is separate from the C# FSM_API console demo and from Visualize's C# backend contracts.

**[Open the guided demonstration gallery](demonstrations/README.md)** — follow the progression from illustration, to actual FSM_API execution and replayable traces, to FSM_COS equivalence checks, advanced simulation, and measured stress workloads. Each stage states what its evidence does—and does not—establish.

**[The Gauntlet experience](site/index.html)** — preview the no-dependency Pages experience locally by opening `site/index.html` in a browser. Choose the CSS-3D walk mode to move through perspective demonstration bays with WASD/arrow keys and inspect a station terminal by click/Enter, or use the accessible static evidence index. The walk mode is presentation navigation, not a simulation or Renderer integration. A pinned Playwright Chromium workflow exercises the eight-station index, reduced motion, walk navigation, station-07 semantic terminal, host-policy teaching trace, Escape exits, mobile fallback, and uncaught browser errors. GitHub Actions builds and validates a provenance-stamped Pages artifact on development changes; publication is gated behind a manual workflow dispatch with `deploy=true` through CiAi.

**[SimpleDemos / The Gauntlet experience brief](docs/EXPERIENCE_BRIEF.md)** — the StoryBuilder handoff describing the visitor journey, station boundaries, evidence vocabulary, ecosystem placement, and acceptance contract.

**[Branch reconciliation checkpoint](docs/BRANCH_RECONCILIATION.md)** — preserves the current six-branch inventory, unique work, and draft-PR blockers without deleting or merging anything.

**[New: Drone Construction living proof](projects/DroneConstruction/README.md)** — run the real deterministic construction simulation in CI, download the generated animated HTML artifact, and inspect the evidence and limits. This is a small real-snapshot showcase, not a claim of 100,000 construction agents or production GPU rendering.

**[REST city-weather demonstration](docs/REST_CITY_WEATHER_DEMO.md)** — compare Visualize-only, Renderer + GUI textual, and combined paths over one free Open-Meteo REST response. The Visualize artifact is a CPU-side static SVG proof; the WPF host uses GUI.WPF for the textual tree.

## Foxes & Dogs habitat domain

A separate [Foxes & Dogs habitat domain](FoxesAndDogs/README.md) now captures the requested patrol behavior without changing the existing QuickBrownFox FSM experiment. Its C#/.NET 10 model keeps sleeping dogs stationary and moves each fox along one configured axis, reversing exactly at the inclusive endpoints. The domain and its focused tests are included in `SimpleDemos.slnx`.

Run its deterministic domain tests:

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
```

This is a domain proof, not a 3D exhibit or a Pages-ready runtime. Workshop-native Renderer, Visualize, interaction, and host integration remain outstanding; third-party rendering engines are explicitly excluded.

The original C#/.NET fox-and-dog playground remains the starter sample: learn how finite state machines coordinate behavior, inspect the larger 2D multi-agent implementation, and run the separate worker-throughput benchmark. The wider repository also carries bounded composition, simulation, presentation, interaction, and workflow-governance demonstrations; each station distinguishes a browser illustration, executable proof, proposal, or provider observation. The separate OntologyPaces proposal remains isolated on a stale draft branch and is not part of `development`.

**The point is not to animate a fox. The point is to make behavior explicit:** agents have state, conditions trigger transitions, and state callbacks determine what happens next.

## Export a trace from the real C# FSM

The browser playground above is an independent illustration. To create replayable evidence from the **actual C# FSM_API run**, execute this from the repository root:

```powershell
dotnet run --project QuickBrownFox/QuickBrownFox.csproj -- --export-trace docs/fox-fsm-trace.json
```

This bounded mode disables console chatter, runs the real processing groups and agent FSMs, and writes per-frame agent state, position, and speed snapshots to the requested JSON path. It stops when the sample reaches its normal end or after 30 updates. The trace is an exported observation of the C# run, not an animation by itself. Open `samples/PrimitiveGallery/fsm-trace-replay.html` from a local checkout of [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize), choose the JSON file you exported, and scrub or play the recorded frames. The browser replays recorded values; it does not execute FSM_API.

## FSM_COS stress comparison

The first source-integrated comparison runner is in [`Stress/FSM_COS`](Stress/FSM_COS/Program.cs). It composes the existing worker workload as a MicroBundle through FSM_COS, then lets the local console host own warm-up, ticking, timing, aggregation, and CSV output.

This project references the sibling FSM_COS repository source so the experiment can move with the active development branch before any NuGet release is assumed. Clone `TheSingularityWorkshop.FSM_COS` beside `SimpleDemos`, then run:

~~~powershell
dotnet run --project Stress/FSM_COS/Stress.FSM_COS.csproj --configuration Release
~~~

The runner uses an in-memory catalog to isolate composition from artifact delivery. It emits `fsm_cos_stress_comparison.csv` in the current working directory. Direct setup, FSM_COS composition, bundle-load time, and steady-state updates are reported separately. The CI equivalence gate requires **1,000 worker updates and 3,000 payload operations per measured tick** from both paths before it writes the CSV. Raw trial rows include runtime, OS, logical processor count, configuration, commit, and allocation observations; the console reports minimum, median, and maximum across seven trials.

[The latest verified FSM_COS stress comparison (#54)](https://github.com/TrentBest/SimpleDemos/actions/runs/47954533131) validates both direct/composed trace comparisons, the stress runner, paired analysis, and artifact upload. Its [raw and paired benchmark evidence](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16119313818) contains the generated CSV and analysis outputs. This remains workload-specific evidence; it does **not** establish a universal speedup or overhead claim.

Run #54 preserves the [direct and FSM_COS-composed fox-and-dog trace files](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16119729913) and the [advanced 2D trace comparison](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16119418503) so both identical-frame comparisons can be inspected and replayed.

### Run the original fox-and-dog demo through FSM_COS

The separate [`QuickBrownFox/FSM_COS`](QuickBrownFox/FSM_COS/Program.cs) runner loads the existing `SimpleDemoContext` as a MicroBundle, then lets the host drive the same `Main` processing group and export observable frames:

```powershell
dotnet run --project QuickBrownFox/FSM_COS/QuickBrownFox.FSM_COS.csproj --configuration Release -- fox-dog-fsm-cos-trace.json
```

This source-integrated runner expects the FSM_COS repository checked out beside `SimpleDemos`, as described above. The validation workflow also exports the direct FSM_API trace and compares its frame snapshots with the FSM_COS-composed trace. The current CI check passed with identical observable frames. This demonstrates behavior preservation through composition; it does not claim FSM_COS owns the update loop or that the composition layer is faster.

### Run the advanced 2D fox-and-dog simulation through FSM_COS

The advanced 100 × 100 simulation now has a separate [FSM_COS runner](QuickBrownFox/FSM_COS/Advanced/Program.cs). It uses a fixed seed and a bounded 30-frame trace so the direct and composed paths can be compared reproducibly:

```powershell
dotnet run --project QuickBrownFox/FSM_COS/Advanced/Advanced.FSM_COS.csproj --configuration Release -- advanced-fox-dog-fsm-cos-trace.json
```

The direct control is `dotnet run --project QuickBrownFox/QuickBrownFox.csproj --configuration Release -- --export-advanced-trace advanced-fox-dog-direct-trace.json`. CI compares the full observable snapshots for all foxes and dogs, including state, position, visibility, and collision data. The passing run produced identical frames and preserves both trace files in the [advanced trace artifact](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16117655970).

The main `SimpleDemos CI` workflow also runs the direct advanced trace twice from fresh processes, requires byte-for-byte identical output, and validates all 30 frames for sequential frame numbers, 20 unique agents, finite coordinates, and 100 × 100 bounds. It uploads the direct trace as `advanced-fox-dog-simulation-trace`. This is a deterministic replay and invariant gate; it is separate from the direct-versus-FSM_COS comparison and does not claim broader behavioral coverage.

The direct baseline remains in [`Stress/Program.cs`](Stress/Program.cs). The measurement rules and known historical-baseline caveats are in [`FSM_COS stress benchmark protocol`](docs/FSM_COS_STRESS_BENCHMARK.md).

## FSM_UserIO semantic interaction consumer

The [compiled semantic-interaction consumer](samples/FsmUserIoSemanticProof/README.md) proves the SimpleDemos adapter/host boundary against the current FSM_UserIO development source. Deterministic keyboard and pointer fixtures converge on one intent, carry observation/expression/payload/correlation values, and receive host-owned accept/reject feedback. The [dedicated CI workflow](.github/workflows/userio-semantic-proof.yml) records the exact FSM_UserIO source SHA in a downloadable proof manifest.

Clone FSM_UserIO into `dependencies/FSM_UserIO`, then run:

```powershell
dotnet run --project samples/FsmUserIoSemanticProof/FsmUserIoSemanticProof.csproj --configuration Release
```

The expanded contracts are development-source only; the published `0.1.0-alpha.1` package remains the earlier SemanticIntent-only baseline. Fixture adapters do not acquire live devices, FSM_UserIO does not authorize requests, and the sample executes no domain operation.

## AI-facing CI proof

SimpleDemos also hosts the first cross-repository [CiAi live-run demonstration](demonstrations/02-ciai-live-run.md). The [GitHub Actions workflow history](https://github.com/TrentBest/SimpleDemos/actions/workflows/ciai-live-demo.yml) shows the read-only observation runs triggered by `development` pushes. Inspect the selected run's logs for the provider facts and evidence URL. This is provider-ingestion proof—not yet an LLM-driven or action-executing workflow.

## Minesweeper: ownership handoff

The deterministic, host-independent Minesweeper domain and its proposed WPF host were developed here, but this capability overlaps with GitHackforFun's existing 3D Minesweeper project. Further Minesweeper feature work is paused in SimpleDemos while the ownership decision is coordinated in [GitHackforFun issue #5](https://github.com/TrentBest/GitHackforFun/issues/5).

The source and tests remain available in this repository for review; [draft PR #12](https://github.com/TrentBest/SimpleDemos/pull/12) is still open and unmerged. No transfer, deletion, or merge is implied. The Gauntlet's current interaction/concurrency station now showcases the separate FSM_API concurrency experiment instead.

Launch the first interactive Windows manifestation with `dotnet run --project Minesweeper.Wpf/Minesweeper.Wpf.csproj`. Left-click reveals; right-click flags; **New board** advances to the next reproducible seed. The WPF host delegates all game rules to the domain. During play, `CellSnapshot` keeps mine placement private; after a loss, the domain discloses the complete mine layout so the host can show the final board without reconstructing hidden game state.

## 🔵 00 · The problem

A fox walks toward a goal. A dog is asleep in its path. The fox can see obstacles, jump, collide, or flee; the dog can wake, chase, and catch the fox. The outcome depends on what each agent can observe and which transition conditions become true.

Without an explicit model, this behavior can quickly become a tangle of nested `if` statements. Here, each agent's behavior is organized into named states and transitions.

## 🟩 01 · What this demonstrates

- **FSM definitions:** build named states, transition conditions, and enter/update/exit callbacks.
- **Context-driven behavior:** each FSM operates on an ordinary C# context implementing `IStateContext`.
- **Multiple instances:** the same named FSM definition can control individual agents.
- **Processing groups:** the demo separates application-level work from agent updates.
- **Interaction between FSMs:** when the dog catches the fox, the dog's behavior requests a transition on the fox's FSM.
- **A larger simulation:** the repository also contains an advanced 2D simulation implementation with multiple foxes and dogs.
- **A separate worker-throughput benchmark:** explores high-volume FSM update throughput. This is a workload experiment, not a portable benchmark result.

## 🟧 02 · Why FSM_API?

FSM_API separates *what state an agent is in* from *the data describing that agent*. The fox does not need to know how the application loop is implemented; it defines behavior and exposes context. The application coordinates sensing and updates.

That makes the behavior inspectable and easier to extend: add a state, define a transition, and implement the callbacks without rewriting the entire simulation loop.

## 🔺 03 · How the agents behave

### 🦊 The quick brown fox

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Walking
    Walking --> Jumping : ShouldJump
    Jumping --> Walking : ShouldLand
    Walking --> Fleeing : ShouldFlee
    Mangled : externally requested state
    note right of Mangled
      Dog requests this state
      on a successful catch.
      No normal transition is declared.
    end note
```

The basic fox definition includes `Walking`, `Jumping`, `Fleeing`, and `Mangled`. It jumps when an obstacle is close, returns to walking when its jump completes, and flees after a dog collision. The dog can directly request the fox's `Mangled` state.

### 🐕 The lazy sleeping dog

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Sleeping
    Sleeping --> Awake : collision wakes dog
    Awake --> Chasing : fox is visible
    Chasing --> Mangling : fox collision
    Mangling --> [*]
```

The dog starts asleep. A collision wakes it; seeing the fox allows it to chase; a collision while chasing triggers its mangling behavior and requests the fox's `Mangled` state.

### 🦊🐕 Many agents, shared environment

<p align="center">
  <img src="docs/assets/many-foxes-and-dogs.svg" alt="Schematic multi-agent world with multiple foxes and dogs, showing example visibility ranges and shared environment sensing." width="100%" />
</p>

The advanced source files extend the same idea into a 100 × 100 2D environment with multiple foxes and dogs, destinations, visibility, and collision checks. The deterministic `--export-advanced-trace` path advances the real C# simulation for up to 30 frames and checks the fixed 20-agent population, finite coordinates, and world bounds after every update. Visible chasing dogs now drive the fox's flee movement; escape selection evaluates only in-bounds orthogonal moves and maximizes separation, so a world edge cannot clamp a preferred escape into a stationary step. Foxes resume walking when only idle/sleeping dogs remain visible. Dogs select the nearest visible living fox, stop chasing when it leaves sight or becomes terminally `Mangled`, and do not remain awake for mangled foxes. Fox path selection uses a stable X-first tie-break so the jump predicate and movement update inspect the same next square. The optional `StopWhenAllFoxesDone` policy now treats only `Mangled` as terminal; `Idle` is transient because an idle fox can select a new destination on its next update, and an empty fox population cannot trigger completion vacuously. These files are an advanced implementation to explore; **the current interactive console entry point launches the basic demo and optional stress test, not the advanced simulation**.

## ⭐ 04 · See it in a minute

### Requirements

- .NET 10 SDK
- Internet access on first restore, to retrieve the published FSM_API NuGet package

### Run the fox-and-dog demo

From the repository root:

```bash
dotnet run --project QuickBrownFox/QuickBrownFox.csproj
```

This executable demo references the published `TheSingularityWorkshop.FSM_API` NuGet package (version `1.0.13`) through `QuickBrownFox.csproj`. Restore resolves the package containing the compiled FSM_API assembly; the project does not depend on a developer-specific local DLL path. Watch the console output as the fox walks, detects the dog, jumps, and updates its position. The dog reacts to the shared environment's visibility and collision results. The demo ends when the fox reaches its goal, is mangled, or a key is available to stop the run.

When prompted, press **Y** to start the separate in-process dynamic fox-and-dog stress simulation; press any other key to skip it. This legacy console workload is distinct from **The Gauntlet**, the visitor-facing Pages demonstration gallery. The stress simulation can grow its population dynamically and may consume substantial CPU, so skip it for the first tour.

### Advanced fox-and-dog replay (20 agents)

The advanced simulation is a separate deterministic execution path: 15 foxes and 5 dogs run in a 100 × 100 world through the `Environment`, `Dogs`, and `Foxes` processing groups. Export its 30-frame trace with:

```bash
dotnet run --project QuickBrownFox/QuickBrownFox.csproj -- --export-advanced-trace artifacts/advanced-simulation-trace.json
```

The export advances the actual C# FSMs, validates population/coordinate/world-bound invariants after each update, and writes snapshots suitable for replay inspection. CI runs this command twice in fresh processes, requires byte-identical output, validates the JSON contract, and uploads the canonical [advanced fox-and-dog trace artifact](https://github.com/TrentBest/SimpleDemos/actions/runs/49072812679/artifacts/16658329981). This is deterministic replay and invariant evidence, not exhaustive scenario-level behavioral coverage or an interactive real-time viewer.

### Restore and build the solution

```bash
dotnet restore SimpleDemos.slnx
dotnet build SimpleDemos.slnx --no-restore
```

The separate worker-throughput benchmark is launched with `dotnet run --project Stress/Stress.csproj`. It writes `benchmark_data.csv` and `article_table.txt` into its working directory and can attempt very large worker counts. Run it deliberately, not as part of a quick tour. Results depend on the machine, runtime, and workload; do not treat one run as a universal performance claim.

`MultiThreadedStress/` is a bounded [FSM_API update-ownership and lifecycle experiment](MultiThreadedStress/README.md). It compares shared-group and independent-group FSM updates, both serialized on the API's designated update-owner thread; it also verifies condition-driven state transitions, repeated create/enter/update/exit/destroy cycles, and failure/cancellation cleanup. Only non-FSM controls use parallel workers. Benchmark #35 passed all four worker-count jobs and all five scenarios; every row passed correctness, with one recorded API tick-threshold warning and zero API errors. CSV rows carry exact provenance, numeric lifecycle/transition evidence, cleanup-self-test status, and INFO/WARNING/ERROR counts; min/median/max timing is shown only when every measured trial passes correctness. This remains an exploratory workload—not a blanket thread-safety guarantee or portable performance claim.

### Explore the implementation

| Start here | What to look for |
| :--- | :--- |
| [`Program.cs`](QuickBrownFox/Program.cs) | Application loop and optional stress-test prompt |
| [`SimpleDemoContext.cs`](QuickBrownFox/SimpleDemoContext.cs) | Environment sensing, processing groups, and shutdown |
| [`QuickBrownFox.cs`](QuickBrownFox/QuickBrownFox.cs) | Fox states, callbacks, and transition conditions |
| [`LazySleepingDog.cs`](QuickBrownFox/LazySleepingDog.cs) | Dog states and cross-FSM transition request |
| [`AdvancedDemoContext.cs`](QuickBrownFox/AdvancedDemoContext.cs) | Advanced multi-agent simulation setup |
| [`AdvancedDemoEnvironment.cs`](QuickBrownFox/AdvancedDemoEnvironment.cs) | Shared environment and agent sensing |
| [`Stress/Stress.cs`](Stress/Stress.cs) | Stress-test worker context and update workload |

### The pattern in miniature

An FSM definition describes behavior once; each instance supplies its own context:

```csharp
FSM_API.Create.CreateFiniteStateMachine("QuickBrownFoxFSM", -1, "Update")
    .State("Walking", OnEnterWalking, OnUpdateWalking, OnExitWalking)
    .State("Jumping", OnEnterJump, OnUpdateJumping, OnExitJumping)
    .State("Fleeing", OnEnterFleeing, OnUpdateFleeing, OnExitFleeing)
    .Transition("Walking", "Jumping", ShouldJump)
    .Transition("Jumping", "Walking", ShouldLand)
    .Transition("Walking", "Fleeing", ShouldFlee)
    .BuildDefinition();
```

This is an excerpt of the pattern in the source, not a standalone program: the callbacks and predicates are methods on the fox context. Read the full implementation for the data each condition inspects.

### Documentation and theory

- [FSM_COS stress benchmark measurement contract](docs/FSM_COS_STRESS_BENCHMARK.md) — apples-to-apples workload, timing boundaries, and evidence ladder
- [FSM_API repository](https://github.com/TrentBest/FSM_API) — source, guides, and tests
- [FSM_API on NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API/) — install the package
- [FSM builder deep dive](https://github.com/TrentBest/FSM_API/blob/development/Documentation/User%20Guide/04_FSM_Builder_Deep_Dive.md) — states, transitions, and construction
- [The Singularity Workshop](https://github.com/TrentBest) — related projects and experiments

---

<p align="center">
  <strong>Understand the behavior. Inspect the state. Change the system.</strong><br/>
  <a href="https://github.com/TrentBest">The Singularity Workshop</a>
</p>

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>


## Foxes & Dogs — optional capture vignette contract

The baseline deterministic habitat remains unchanged: dogs sleep in fixed positions while foxes patrol a bounded axis. A separate `FoxCaptureVignette` now provides a stateless, replayable 10-second presentation timeline for the optional slapstick scene: dog reaches into the dust cloud, the cloud shakes, the cartoon fox is revealed with X eyes, the dog releases it, a tombstone manifests, and an angel fox ascends. This is authored presentation timing only; it does not simulate contact or mutate the baseline habitat. See [the capture vignette contract](FoxesAndDogs/CAPTURE_VIGNETTE.md) and its focused tests.

The cross-repository integration contract is now grounded in current public APIs:
- Gestures: `GestureDefinition`, `GestureKeyframe`, named `PoseTransform` channels, `GestureEvaluator.Evaluate` → `EvaluatedPose`; `GesturePlayback` and `GestureSequencePlayback` provide host-driven lifecycle, pause/resume, and cancellation. A generic consumer-side QuadrupedRigMap and QuadrupedGestureAdapter now map arbitrary Gesture named channels to arbitrary local node names in a concrete quadruped rig; actual fox/dog asset mappings are still required.
- Renderer: `RenderSceneSnapshot` projects authoritative source entities/resources into a `RenderFrame`.
- Visualize: `RendererFrameAdapter.AdaptWithProvenance` maps that frame into a `VisualizerFrame` while retaining source identity/revision. Visualize also has a StoryBuilder-authored scene/beat manifest projection.
- Physics/host owns contact and achieved physical outcomes; StoryBuilder owns canonical scene/beat identity and visitor continuity.

These contracts establish a credible integration route, not a completed 3D animal presentation. The native scene/resource/geometry manifest, actual fox/dog asset node mappings, browser host, opening cinematic, browser acceptance, and Pages artifact remain open work. No third-party renderer is permitted.
