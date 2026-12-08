# SimpleDemos demonstration gallery

## Gallery station index

The visitor-facing [Gauntlet](../site/index.html) presents these eight stations in this order. “Owner” identifies the authority for the capability—not necessarily the author of this gallery card.

| Station | Implementation owner | Evidence shown | Boundary |
| --- | --- | --- | --- |
| Fox & Sleeping Dog | FSM_API owns FSM semantics; SimpleDemos owns the browser illustration | Hand-authored browser model | Not production FSM execution or an equivalence proof |
| Real FSM execution | FSM_API | C# sample and exported execution trace | One sample/workload; not a composition proof |
| Direct vs. FSM_COS | FSM_API + FSM_COS | Bounded deterministic trace comparison | Tested scenarios only; performance is a separate, still exploratory question |
| Drone Construction | Experiences owns simulation state; Renderer owns representation; Visualize / GUI.SVG own presentation | Deterministic snapshot replay and a separate CPU/SVG frame artifact ([verified run #10](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515)) | Small bounded run; not a hosted live app, GPU proof, or 100,000-agent result |
| One Snapshot, Three Views | Visualize, Renderer, and GUI own their respective presentation paths; SimpleDemos owns the sample adapters | Builds and three paths against a deterministic offline fixture | CI does not call the live weather API; CPU/SVG is not GPU execution |
| Minesweeper | SimpleDemos owns the host-independent game model | Deterministic domain model; proposed WPF host in [PR #12](https://github.com/TrentBest/SimpleDemos/pull/12) | WPF proposal is open and unmerged |
| Semantic Bundle Resolution | Ontology + ProtocolAi + MicroBundle contracts | Executable proposal and compiled-materializer probe in [PR #2](https://github.com/TrentBest/SimpleDemos/pull/2) | Open and unmerged; retrieval, cache verification, materialization, and FSM_COS resolution are not yet one end-to-end path |
| CiAi: Observe a Live Run | CiAi owns the read-only run observer; SimpleDemos owns the demonstration workflow | Read-only observation of successful CiAi run [#3](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/40027841199) | Not LLM-driven decisions, autonomous authorization, or arbitrary execution |

This page is the guided path through the repository. Each stage answers a different question; do not treat a picture, a successful build, a behavioral equivalence check, and a performance benchmark as interchangeable evidence.

## 1. See the behavior

**Start:** [Fox-and-sheepdog browser playground](../docs/fox-and-sheepdog.html)  
**Companion:** [Animated number-line SVG](../docs/assets/fox-dog-number-line.svg)

Explore the fox, sleeping dog, and behavior parameters in the browser. This is a hand-modeled illustration, not a live execution of the C# FSM_API assembly.

**Shows:** how visible behavior can be explained in terms of states, conditions, and reactions.  
**Does not prove:** that the browser simulation is executing the production C# FSM or that the two implementations are behaviorally identical.

## 2. Run the real FSM_API sample

From the repository root, with the .NET 10 SDK installed:

```powershell
dotnet run --project QuickBrownFox/QuickBrownFox.csproj --configuration Release
```

This executable uses the published `TheSingularityWorkshop.FSM_API` NuGet package (version `1.0.13`). It runs the original fox-and-dog sample and writes its observable behavior to the console.

To export a bounded, replayable trace instead:

```powershell
dotnet run --project QuickBrownFox/QuickBrownFox.csproj --configuration Release -- --export-trace docs/fox-fsm-trace.json
```

The trace records the actual C# run's frames, agent states, positions, and speeds. Replay it using `samples/PrimitiveGallery/fsm-trace-replay.html` in a local checkout of [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize).

**Shows:** actual FSM_API execution and a portable observation of that run.  
**Does not prove:** anything about FSM_COS composition until compared with the corresponding composed trace.

## 3. Compare direct execution with FSM_COS composition

The dedicated runner is `QuickBrownFox/FSM_COS/Program.cs`.

```powershell
dotnet run --project QuickBrownFox/FSM_COS/QuickBrownFox.FSM_COS.csproj --configuration Release -- fox-dog-fsm-cos-trace.json
```

The runner requires the `TheSingularityWorkshop.FSM_COS` repository checked out beside `SimpleDemos`. The `fsm-cos-stress-comparison` GitHub Actions workflow runs both direct and composed paths and compares their frame snapshots.

**Shows:** the same sample's observable behavior is preserved through the tested composition path when the direct and composed trace comparison passes.  
**Does not prove:** that FSM_COS owns the host's update loop, improves performance, or preserves every possible workload.

## 4. Scale up to the advanced 2D world

The advanced example models a 100 × 100 environment with multiple foxes and dogs. The direct path is:

```powershell
dotnet run --project QuickBrownFox/QuickBrownFox.csproj --configuration Release -- --export-advanced-trace advanced-fox-dog-direct-trace.json
```

The FSM_COS-composed path is:

```powershell
dotnet run --project QuickBrownFox/FSM_COS/Advanced/Advanced.FSM_COS.csproj --configuration Release -- advanced-fox-dog-fsm-cos-trace.json
```

The composed runner also requires the sibling FSM_COS checkout. CI compares the bounded, fixed-seed traces, including state, position, visibility, and collision observations.

**Shows:** equivalence for the bounded advanced scenario and observations covered by the automated comparison.  
**Does not prove:** full-scale simulation performance, all seeds, all agent counts, or universal equivalence.

## 5. Measure the worker workload

The original direct baseline is `Stress/Program.cs`. The FSM_COS comparison host is `Stress/FSM_COS/Program.cs`.

```powershell
dotnet run --project Stress/Stress.csproj --configuration Release
dotnet run --project Stress/FSM_COS/Stress.FSM_COS.csproj --configuration Release
```

The FSM_COS comparison runner needs the sibling FSM_COS checkout. It emits raw trial data and separates setup/composition costs from steady-state ticking. See the [benchmark protocol and current interpretation](../docs/FSM_COS_STRESS_BENCHMARK.md) before drawing conclusions.

**Current evidence:** two captures are not enough to establish a repeatable FSM_COS speedup. Paired outcomes varied between captures; allocation observations did not establish an advantage. Keep performance claims provisional until controlled order, additional independent runs, phase instrumentation, and robust statistics are in place.

**Does not prove:** a universal speedup or overhead percentage, behavior under every lifecycle/scaling pattern, or a product-readiness level.

## 6. Cross-repository orchestration proof

The [CiAi live-run demonstration](02-ciai-live-run.md) uses a GitHub Actions workflow to observe a known-good run from CiAi.

**Shows:** a read-only cross-repository run-evidence workflow.  
**Does not prove:** LLM-driven decisions, arbitrary tool execution, or a production orchestration loop.

## 7. Drone Construction: simulation to living artifact

**Start:** [Drone Construction project](../projects/DroneConstruction/README.md)  
**Implementation:** [Experiences Drone Construction](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/experiences/DroneConstruction)  
**Presentation handoff:** [Visualize Drone Construction proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter/DroneConstructionProof)

Run the [verified showcase workflow](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515). The run passed both jobs: `build-showcase` and `renderer-presentation-proof`. Download `drone-construction-browser-showcase` for the deterministic simulation's snapshot replay and `drone-construction-renderer-gui-svg-proof` for the separate Renderer → Visualize → GUI.SVG output. Each artifact includes a `source-provenance.txt` sidecar recording exact resolved source SHAs and workflow context. The renderer manifest verifies one individually selected authoritative agent, two aggregate glyphs representing two agents, and three explicitly illustrative scenario overlays; the overlays are not simulation state.

**Shows:** a small real simulation run, snapshot-derived browser frames, and an automated cross-repository CPU/SVG frame submission with stable entity IDs and run/tick/sequence provenance.  
**Does not prove:** a hosted live application, GPU submission, starvation freedom, or 100,000 construction agents.

---

## 8. REST city weather: one response, three presentation paths

**Start:** [REST city-weather demonstration](../docs/REST_CITY_WEATHER_DEMO.md)

Retrieve current Tacoma weather from the free, no-key Open-Meteo REST API. The sample normalizes one response into one immutable snapshot, then selects one of three paths:

- **Visualize:** direct Visualize frame submission to the CPU-side static SVG backend; Renderer is not invoked by this path.
- **Renderer + GUI:** Renderer advances its FSM-backed representation state, GUI.Core describes the textual observation, and GUI.WPF manifests the tree as native controls.
- **Combined:** the same snapshot feeds both the textual GUI and the Visualize SVG artifact.

CI builds the console and WPF hosts and runs all three paths against a deterministic offline fixture. That verifies the adapters and sample flow without claiming a live API call during CI.

**Shows:** one REST response can feed independent visual and semantic/textual presentation paths, with the combined mode sharing the same snapshot.  
**Does not prove:** production GPU execution, Renderer-owned text serialization (the sample maps its representation decision into GUI.Core), or the reliability/availability of the external API.

## Evidence vocabulary

- **Illustration:** communicates a model; may be independently hand-authored.
- **Build/run:** source compiles and the named executable completes.
- **Trace:** values exported from a particular execution.
- **Equivalence check:** the tested observable outputs match under the comparison's stated inputs and scope.
- **Benchmark:** measured results under a documented workload and environment; conclusions remain bounded by the experimental design.

When linking a demonstration elsewhere, state which evidence level it provides and what remains unproven.
