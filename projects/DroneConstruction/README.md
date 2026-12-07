# Drone Construction — a living proof

**Watch the real simulation, not just a concept picture.** This project runs the deterministic Drone Construction simulation, captures committed snapshots, and packages those snapshots as an animated, self-contained HTML artifact.

## Try it now

1. Open the [verified Drone Construction showcase run #10](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515) (or the [workflow history](https://github.com/TrentBest/SimpleDemos/actions/workflows/drone-construction-showcase.yml) for later runs).
2. Under **Artifacts**, download the browser replay and Renderer-to-GUI.SVG proof.
3. Extract the HTML file from `drone-construction-browser-showcase` and open it in a modern browser. The second artifact contains the downstream SVG frame, manifest, and source-provenance sidecar.

The [showcase workflow history](https://github.com/TrentBest/SimpleDemos/actions/workflows/drone-construction-showcase.yml) contains the build and presentation-proof runs. Each job now uploads a `source-provenance.txt` sidecar that records the exact resolved commit SHA for every checked-out repository, the requested ref, the workflow run/attempt, and the .NET SDK version. The HTML page is generated from captured simulation snapshots; it is not a prerecorded storyboard. The second artifact is a real CPU/SVG presentation proof: one authoritative drone is rendered individually, two further agents are represented by bounded aggregate glyphs, and three separately identified scenario overlays illustrate proposed corridor/protected-volume concepts. Its manifest records the selected entity ID, aggregate IDs and member IDs, draw counts, observer sequence, and run/tick provenance. The overlays are explicitly labeled as illustrative fixtures, not authoritative simulation state. The provenance sidecar lets a reader reproduce the same source set rather than silently rebuilding against whatever `development` points to later.

## What this small run demonstrates

- Three construction agents share a finite block supply.
- The simulation advances in discrete ticks and places three required blocks.
- Captured snapshots are projected into an isometric SVG view and replayed in the browser.
- The separate renderer proof preserves one selected drone as an individual entity and represents the remaining two agents as two aggregate glyphs; three scenario overlays are presentation fixtures, not simulation outputs.
- The run is bounded and deterministic, making it suitable as an inspectable first proof.

## Reproduce locally

Requires the .NET 10 SDK (the repository's pinned SDK line). For an exact reproduction, download `source-provenance.txt` from the browser-showcase artifact, clone [TheSingularityWorkshop.Experiences](https://github.com/TrentBest/TheSingularityWorkshop.Experiences), and check out the commit recorded as `experiences.sha` before running from the repository root:

```sh
git clone https://github.com/TrentBest/TheSingularityWorkshop.Experiences.git
cd TheSingularityWorkshop.Experiences
git checkout <experiences.sha from source-provenance.txt>
dotnet run --project samples/DroneConstructionShowcase/DroneConstructionShowcase.csproj --configuration Release -- ./artifacts/drone-construction-showcase.html
```

Open `artifacts/drone-construction-showcase.html` in your browser. The presentation-proof sidecar records exact SHAs for Visualize, Experiences, Renderer, GUI, FSM_API, ProtocolAi, and MicroBundleDomain, plus the SimpleDemos revision and .NET SDK. Those source repositories are required because the proof builds the integrated source-mode dependency graph.

## Architecture and limits

- **Experiences** owns authoritative simulation state and immutable snapshots.
- **Renderer** owns observer-relative representation policy.
- **Visualize / GUI.SVG** provide the downstream frame and presentation path.

The browser artifact currently proves the small simulation-to-SVG replay path. The separate end-to-end Renderer → Visualize → GUI.SVG integration proof is available in [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter/DroneConstructionProof), but it is not yet the same as a hosted, continuously updating observer-relative application.

This is **not** evidence of 100,000 construction agents, starvation-free routing, a production GPU path, or a deployed live web application. The current scoped readiness estimate for the broader 100,000-agent showcase is **60%**. We will raise that estimate only as those milestones are implemented and verified.

## Evidence

- [Verified cross-repository build and artifact run #10](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515) — both browser replay and Renderer → Visualize → GUI.SVG frame/manifest jobs passed; exact-source provenance sidecars are included. [Workflow history](https://github.com/TrentBest/SimpleDemos/actions/workflows/drone-construction-showcase.yml).

- [Experiences implementation and gallery](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/experiences/DroneConstruction)
- [Drone Construction integration proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter/DroneConstructionProof)
- [100k scale validation protocol](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/experiences/DroneConstruction/design/100K_SCALE_VALIDATION.md)
- [Latest generated artifact workflow](https://github.com/TrentBest/SimpleDemos/actions/workflows/drone-construction-showcase.yml)
