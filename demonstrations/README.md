# SimpleDemos demonstration gallery

This is the technical companion to the visitor-facing [Gauntlet](../site/index.html). The sections below follow the gallery's eight stations in order. A picture, executable run, trace comparison, presentation artifact, provider observation, and benchmark are different evidence classes; never substitute one for another.

## 1. The Fox & the Sleeping Dog — illustration

**Owner boundary:** FSM_API owns the finite-state-machine semantics; SimpleDemos owns this browser illustration.

**Start:** [Fox-and-sheepdog browser playground](../docs/fox-and-sheepdog.html)  
**Companion:** [Animated number-line SVG](../docs/assets/fox-dog-number-line.svg)

Explore the fox, sleeping dog, and behavior parameters in the browser. This is a hand-modeled illustration, not a live execution of the C# FSM_API assembly.

**Shows:** how visible behavior can be explained in terms of states, conditions, and reactions.  
**Does not prove:** that the browser simulation executes production C# or that the two implementations are behaviorally identical.

## 2. Fox & Dog Behavior Lab — advanced execution

**Owner boundary:** FSM_API owns the state-machine runtime and processing semantics; SimpleDemos owns the multi-agent simulation, deterministic fixture, and observable trace contract.

The visitor-facing [Gauntlet station 02](../site/index.html) links to this 100 × 100 simulation: 15 foxes and 5 dogs execute through the real `Environment`, `Dogs`, and `Foxes` FSM_API processing groups.

Run the actual C# simulation and export its bounded trace:

```powershell
dotnet run --project QuickBrownFox/QuickBrownFox.csproj --configuration Release -- --export-advanced-trace advanced-fox-dog-direct-trace.json
```

The fixed-seed runner advances 30 frames, validates the fixed 20-agent population, finite coordinates, and world bounds after every update, and exports each agent's state, position, visibility, and collision observations. The `SimpleDemos CI` workflow executes the trace twice in fresh processes, requires byte-identical JSON, validates all 30 frames and 600 agent snapshots, and uploads the canonical trace as `advanced-fox-dog-simulation-trace`.

The current movement and target-selection contract is:

- Dogs pursue the nearest visible living fox and move no farther than the remaining target distance, preventing overshoot and zero-vector normalization.
- Foxes flee from the nearest visible chasing dog or a colliding dog. They choose among legal orthogonal moves by greatest separation, so a world boundary cannot clamp an escape into a no-op.
- Foxes stop fleeing when no active chaser or collision remains; seeing an idle or sleeping dog alone is not a threat.
- Dogs stop chasing when their target is no longer visible or becomes `Mangled`, and terminal foxes do not keep dogs awake.
- Fox path selection uses a stable X-first tie-break, ensuring the jump predicate and walking update agree on the next square without consuming random state during predicate evaluation.
- The optional `StopWhenAllFoxesDone` shutdown policy recognizes only `Mangled` as terminal. `Idle` is transient because an idle fox can choose a new destination; an empty fox population cannot satisfy the completion condition.

**Shows:** deterministic replay of the real FSM_API simulation, fixed-population and coordinate invariants, bounded movement, and state-aware threat/target selection.  
**Does not yet prove:** exhaustive transition coverage for chase acquisition/loss, both jump outcomes, mangling, terminal-state handling, or recovery. The trace gate is a replay/invariant contract, not a substitute for scenario-level behavioral regression tests.

The original single-fox/sleeping-dog sample remains available through `QuickBrownFox/QuickBrownFox.csproj` and the separate direct/FSM_COS comparison workflows; it is not the implementation exercised by this advanced gallery station.

## 3. Direct vs. FSM_COS — composition and measurement

**Owners:** FSM_API owns the underlying state-machine semantics; FSM_COS owns composition and assembly preparation; the host owns the update loop.

The dedicated runner is `QuickBrownFox/FSM_COS/Program.cs`:

```powershell
dotnet run --project QuickBrownFox/FSM_COS/QuickBrownFox.FSM_COS.csproj --configuration Release -- fox-dog-fsm-cos-trace.json
```

The runner requires the `TheSingularityWorkshop.FSM_COS` repository checked out beside `SimpleDemos`. The `fsm-cos-stress-comparison` GitHub Actions workflow runs direct and composed paths and compares their frame snapshots.

The advanced example models a 100 × 100 environment with multiple foxes and dogs. The direct path is:

```powershell
dotnet run --project QuickBrownFox/QuickBrownFox.csproj --configuration Release -- --export-advanced-trace advanced-fox-dog-direct-trace.json
```

The FSM_COS-composed path is:

```powershell
dotnet run --project QuickBrownFox/FSM_COS/Advanced/Advanced.FSM_COS.csproj --configuration Release -- advanced-fox-dog-fsm-cos-trace.json
```

CI compares bounded, fixed-seed traces, including state, position, visibility, and collision observations. The direct trace runner also checks the fixed 20-agent population, finite coordinates, and 100 × 100 world bounds after every update. Visible chasing dogs are included in the fox's flee target selection, and dog pursuit is clamped to the remaining target distance to prevent overshoot. The main `SimpleDemos CI` workflow now executes the direct trace twice in fresh processes, compares the JSON byte-for-byte, validates all 30 frames and 600 agent snapshots, and uploads the canonical trace as `advanced-fox-dog-simulation-trace`.

**Shows:** matching observable behavior for the specific deterministic scenarios covered by the automated comparison.  
**Does not prove:** universal equivalence, host-loop ownership by FSM_COS, or a performance advantage.

### Performance is a separate question

The direct baseline is `Stress/Program.cs`; the FSM_COS comparison host is `Stress/FSM_COS/Program.cs`:

```powershell
dotnet run --project Stress/Stress.csproj --configuration Release
dotnet run --project Stress/FSM_COS/Stress.FSM_COS.csproj --configuration Release
```

The runner records raw trial data and separates setup/composition costs from steady-state ticking. Read the [benchmark measurement contract and evidence review](../docs/FSM_COS_STRESS_BENCHMARK.md) before drawing conclusions.

**Current conclusion:** equivalent completed work is gated, but the performance result remains exploratory. Captures have varied, and the evidence does not establish a repeatable FSM_COS speedup. Do not turn the earlier apparent 21% path-median difference into a headline claim.

## 4. Drone Construction — simulation to presentation

**Owners:** Experiences owns authoritative simulation state and immutable snapshots; Renderer owns observer-relative representation policy; Visualize and GUI.SVG own downstream frame presentation.

**Start:** [Drone Construction project guide](../projects/DroneConstruction/README.md)  
**Implementation:** [Experiences Drone Construction](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/experiences/DroneConstruction)  
**Presentation handoff:** [Visualize Drone Construction proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter/DroneConstructionProof)

Run the [verified showcase workflow #10](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515). Both the browser snapshot-replay job and the separate Renderer → Visualize → GUI.SVG presentation-proof job passed. Download `drone-construction-browser-showcase` for the deterministic simulation's snapshot replay and `drone-construction-renderer-gui-svg-proof` for the SVG frame, manifest, and exact-source provenance sidecar.

The renderer manifest verifies one individually selected authoritative agent, two aggregate glyphs representing two agents, and three explicitly illustrative scenario overlays; the overlays are not simulation state. Each artifact includes resolved source SHAs for every checked-out repository.

**Shows:** a bounded real simulation run, replay of committed snapshots, and a separate CPU/SVG presentation proof with stable entity IDs and run/tick/sequence provenance.  
**Does not prove:** a hosted live application, GPU submission, starvation freedom, or 100,000 construction agents.

## 5. One Snapshot, Three Views — presentation

**Owners:** Visualize owns its SVG backend; Renderer owns representation selection; GUI.Core defines the semantic tree and GUI.WPF manifests it. SimpleDemos owns the sample adapters and fixture.

**Start:** [REST city-weather demonstration](../docs/REST_CITY_WEATHER_DEMO.md)

One Open-Meteo response becomes one immutable snapshot, then feeds three paths:

- **Visualize:** direct Visualize frame submission to the CPU-side static SVG backend; Renderer is not invoked by this path.
- **Renderer + GUI:** Renderer advances its FSM-backed representation state, GUI.Core describes the textual observation, and GUI.WPF manifests the tree as native controls.
- **Combined:** the same snapshot feeds both the textual GUI and Visualize SVG paths.

CI builds the console and WPF hosts and runs all three paths against a deterministic offline fixture.

**Shows:** one shared snapshot can feed independent visual and semantic/textual presentation paths.  
**Does not prove:** a live API call during CI, production GPU execution, Renderer-owned text serialization, or external API reliability.

## 6. Independent FSM groups — bounded concurrency experiment

**Owner boundary:** FSM_API owns the runtime and its concurrency contract; SimpleDemos owns this bounded experiment and its measurement harness.

**Start:** [MultiThreadedStress experiment guide](../MultiThreadedStress/README.md)

Run the deliberately bounded experiment with:

```powershell
dotnet run --project MultiThreadedStress/MultiThreadedStress.csproj --configuration Release
```

The experiment compares serial updates of one shared processing group with serial updates of independently configured groups, always on FSM_API's designated update-owner thread, alongside a repeated create/enter/update/transition/exit/destroy lifecycle probe. Each worker must complete exactly its expected callback count; the lifecycle path must complete every initial enter, active exit, condition-driven state transition, and completed-state exit using a fresh context per cycle (group removal invalidates it); the shared-counter control is checked as one aggregate. The runner captures escaped task exceptions and the public FSM_API internal-diagnostic event, distinguishing normal registration notices, update-tick performance warnings, and unexpected API errors. Raw CSV rows include per-worker completion, numeric lifecycle and state-transition counts, cleanup-self-test status, diagnostic, build/source, and environment evidence. Timing summaries are min/median/max and are suppressed for any scenario with a failed correctness trial. Defaults remain intentionally conservative.

The latest [five-scenario fixed-workload matrix run #35](https://github.com/TrentBest/SimpleDemos/actions/runs/48486672804) passed all four worker-count jobs (1, 2, 4, and 8), seven trials each, with 35 rows and 35 columns per artifact. Every row passed correctness and the failure/cancellation cleanup self-tests; lifecycle rows record 500 initial enters, active exits, condition-driven transitions, and completed-state exits. There were zero API errors and one 9 ms tick-threshold warning in the four-worker shared-group trial. Both FSM scenarios are serialized on the designated update-owner thread; parallelism is exercised only by non-FSM controls. The safe independent-group path was 4.6% faster at one worker but 53.0%, 126.8%, and 165.5% slower at two, four, and eight workers respectively on the single Ubuntu 24.04.5 / .NET 10.0.16 runner. These are workload-specific observations, not a universal performance result or a thread-safety guarantee. [SimpleDemos CI #118](https://github.com/TrentBest/SimpleDemos/actions/runs/48486672813) also passed the full build and bounded smoke test. Historical run #28 used unsupported concurrent FSM update calls and is not a supported baseline.

**Shows:** FSM_API updates remain on one designated owner thread; shared-group and independent-group layouts can be compared with per-worker counts, and separate non-FSM controls exercise parallel worker scheduling and contention. Lifecycle, transition, failure, and cancellation cleanup are checked explicitly.  
**Does not prove:** general FSM_API thread safety, concurrent safety of shared registries or mutation paths, or a portable performance advantage. Read the experiment's documented boundaries before interpreting its results.

## 7. Semantic Interaction — FSM_UserIO consumer proof

**Owner boundary:** FSM_UserIO owns the platform-neutral semantic contracts; SimpleDemos owns the deterministic source fixtures, adapter translation, host-policy example, and consumer evidence. StoryBuilder coordinates visitor continuity but does not implement this consumer.

Run the compiled .NET 10 consumer from the repository root after checking out FSM_UserIO into `dependencies/FSM_UserIO`:

```powershell
dotnet run --project samples/FsmUserIoSemanticProof/FsmUserIoSemanticProof.csproj --configuration Release
```

The keyboard Enter and pointer primary-click fixtures converge on the same `SemanticIntent`. The interaction carries a source observation, expression, opaque payload, and correlation context. A separate sample-owned host policy accepts the confirm intent and rejects Delete, then returns correlation-matched `SemanticFeedback`. CI checks the consumer against the FSM_UserIO development project and records the exact resolved dependency SHA in its proof artifact.

**Browser teaching model:** the Gauntlet terminal has a local signal translator for keyboard Enter, pointer primary, and Delete. It is an authored illustration of the semantic flow, not the .NET assembly or live transport. The [Chromium visitor-journey workflow](../.github/workflows/pages-browser-smoke.yml) verifies station navigation, the semantic terminal, accepted/rejected fixture traces, reduced motion, Escape handling, mobile fallback, and zero uncaught page errors.  

**Shows:** a real compiled consumer of FSM_UserIO's expanded development contracts, deterministic adapter translation, host-owned accept/reject policy, and feedback correlation.  
**Does not prove:** live browser-to-.NET transport, native device acquisition, authenticated source provenance, authorization by FSM_UserIO, or execution of a domain operation. The published `0.1.0-alpha.1` package remains the earlier SemanticIntent-only baseline; this consumer intentionally uses development source.

## 8. CiAi — observe a live run

**Owner:** CiAi owns the read-only run observer; SimpleDemos owns the demonstration workflow.

The [CiAi live-run workflow](02-ciai-live-run.md) uses the read-only client from [TheSingularityWorkshop.CiAi](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/tree/development) to inspect successful provider run [#3](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/40027841199). The workflow validates the requested repository and run ID and emits an evidence URL.

**Shows:** cross-repository source consumption and a read-only GitHub Actions evidence observation.  
**Does not prove:** LLM-driven decisions, arbitrary tool execution, autonomous authorization, or a production orchestration loop.

### Advanced fox-and-dog movement and lifecycle contract

The advanced 100 × 100 simulation runs 15 foxes and 5 dogs through the real FSM_API processing groups. Its deterministic `--export-advanced-trace` mode exports 30 frames, and CI runs it twice in fresh processes, requires byte-identical JSON, validates every frame's 20-agent population and finite in-bounds coordinates, then uploads the canonical trace.

The movement contract now includes:
- Dogs stop short of their target rather than overshooting or normalizing a zero-length vector.
- Foxes flee from the nearest visible chasing dog or a colliding dog.
- Flee movement scores legal orthogonal moves and chooses the move that maximizes separation; a boundary cannot clamp the selected escape into a no-op.
- A fox stops fleeing when no active chaser or collision remains, even if an idle/sleeping dog is still visible.
- Dogs choose the nearest visible living fox, stop chasing when that target is no longer visible or becomes `Mangled`, and do not let a terminal fox keep them awake.
- Fox path selection uses a stable X-first tie-break, keeping the `ShouldJump` predicate and walking update aligned on the same next square without consuming random state during predicate evaluation.

**Shows:** deterministic replay, population/coordinate invariants, bounded movement, and state-aware threat/target selection.  
**Does not yet prove:** exhaustive transition coverage for chase acquisition, both jump outcomes, mangling, terminal-state handling, and recovery. The trace gate is a replay/invariant contract, not a substitute for scenario-level behavioral regression tests.

The optional `StopWhenAllFoxesDone` shutdown policy recognizes only `Mangled` as terminal. `Idle` is intentionally not considered completion because the fox's idle update can assign a new destination; an empty fox population also cannot satisfy the completion condition.

## Evidence vocabulary

- **Illustration:** communicates a model; may be independently hand-authored.
- **Build/run:** source compiles and the named executable completes.
- **Trace:** values exported from a particular execution.
- **Equivalence check:** tested observable outputs match under the comparison's stated inputs and scope.
- **Presentation artifact:** a bounded representation produced from a named source snapshot or fixture.
- **Benchmark:** measured results under a documented workload and environment; conclusions remain bounded by the experimental design.
- **Provider observation:** a read-only inspection of an existing external workflow run.

When linking a demonstration elsewhere, state which evidence level it provides and what remains unproven.

## Additional proposal shelf — Semantic Bundle Resolution

The earlier [OntologyPaces proposal in PR #2](https://github.com/TrentBest/SimpleDemos/pull/2) remains available for review, but is not one of the eight current Gauntlet stations. It explores readable manifest keys, ProtocolAi symbol IDs, Ontology semantic addresses, physical artifact IDs, integrity checks, local caching, and a compiled-materializer probe against the real FSM_COS materializer.

**Shows:** distinct identity layers and a compiled fixture materialized through the real assembly materializer.  
**Does not prove:** one end-to-end path joining repository retrieval, cache verification, materialization, and FSM_COS catalog resolution. Transport is deterministic/in-memory and the proposal remains open and unmerged. Azure storage and AnyApp's compiled-in catalog are not connected.
