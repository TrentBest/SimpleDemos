# Foxes & Dogs habitat

This is the deterministic .NET 10 domain slice and first native presentation proof for the Foxes & Dogs habitat demonstration.

## Current behavior contract

- Sleeping dogs are stationary habitat entities with stable IDs and finite 3D positions.
- Each fox patrols exactly one configured world axis between two inclusive endpoints.
- The two coordinates outside the fox's patrol axis remain unchanged.
- Foxes reverse direction at the exact endpoints. Movement reflects unused distance, so a large step cannot overshoot or leave the patrol interval.
- The habitat advances in explicit fixed calls to `Step()` and exposes a monotonically increasing tick.
- Animal IDs are unique across dogs and foxes.
- `QuadrupedGestureAdapter` projects named transforms from the Workshop Gestures `EvaluatedPose` onto an explicit consumer-owned rig map; it does not impose a universal skeleton.
- `FoxesAndDogsGestureFixtures` exposes the shared `CanidGestureCatalog.FoxWalk` procedure. The dog-rest contract consumes `CanidGestureCatalog.DogRest`. These are reference procedures, not a canonical species ontology, production gait, or asset-rig definition.
- The optional `FoxCaptureVignette` is a separate, stateless, deterministic 10-second slapstick timeline. It does not mutate or wake agents in the baseline habitat.

## Run the domain tests

From the repository root, with the sibling Gestures source checked out at `_dependencies/Gestures`:

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
```

The tests cover endpoint reversal, axis preservation for X/Y/Z, oversized-step reflection, stationary dogs, tick progression, identity validation, capture-vignette isolation, repeatable fox-walk evaluation, Gesture-to-quadruped channel mapping, and patrol numeric-boundary validation.

## Native Renderer → Visualize proof

`integrations/FoxesAndDogs.VisualizeProof` is the native frame producer. It advances the authoritative habitat in C#, captures 61 snapshots from tick 0 through tick 240, and exports each through the Workshop Renderer frame contract and Visualize's `VisualizerFrameSubmissionExporter`. The output includes:

- `frames.json`: source provenance, habitat summary, and ordered frame filenames.
- `frame-*.browser-submission.json`: versioned Visualize browser-submission envelopes.
- `foxes-and-dogs.svg`: CPU/SVG diagnostic artifact for the final frame.

The Pages workflow checks out the sibling Renderer, Visualize, FSM_API, ProtocolAi, and MicroBundleDomain repositories and runs this proof before publication. The Visualize-owned browser submission parser and WebGPU backend present the generated frames in `site/native-visualize/`. Browser playback only selects and submits precomputed frames; it does not simulate the animals.

The current geometry is deliberately a minimal cuboid placeholder proof. The shared Gesture channels are not yet projected onto articulated 3D rig meshes. Detailed terrain, boundaries, natural dressing, lighting, camera navigation, keyboard/touch interaction, and a live native frame stream remain follow-on work. No Three.js, Unity, or third-party scene engine is used.

## Architecture boundary

This project owns deterministic habitat state. Renderer owns observer-relative frame decisions; Visualize owns frame adaptation, browser submission serialization, and its WebGPU backend. StoryBuilder coordinates the visitor narrative and shared-world continuity; it does not own or duplicate the simulation. See `CAPTURE_VIGNETTE.md` for beat timing, ownership, and explicit implementation gaps.
