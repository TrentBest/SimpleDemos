# Foxes & Dogs habitat

This is the deterministic .NET 10 domain slice and native presentation proof for the Foxes & Dogs habitat demonstration. See [DOMAIN_MAP.md](DOMAIN_MAP.md) for component ownership and current integration boundaries.

## Current behavior contract

- Sleeping dogs are stationary habitat entities with stable IDs and finite 3D positions.
- Each fox patrols exactly one configured world axis between two inclusive endpoints.
- The two coordinates outside the fox's patrol axis remain unchanged.
- Foxes reverse direction at the exact endpoints. Movement reflects unused distance, so a large step cannot overshoot or leave the patrol interval.
- The habitat advances in explicit fixed calls to `Step()` and exposes a monotonically increasing tick.
- Animal IDs are unique across dogs and foxes.
- `QuadrupedGestureAdapter` projects named transforms from the Workshop Gestures `EvaluatedPose` onto an explicit consumer-owned rig map; it does not impose a universal skeleton.
- `FoxesAndDogsGestureFixtures` exposes the shared `CanidGestureCatalog.FoxWalk` procedure. The dog-rest contract consumes `CanidGestureCatalog.DogRest`. These are reference procedures, not a canonical species ontology, production gait, or asset-rig definition.
- `FoxJumpEncounter` supplies a deterministic approach → jump → land → depart path for a second fox. Its presentation arc clears the stationary sleeping dog; it does not claim a physics/collision result.
- The optional `FoxCaptureVignette` remains a separate, stateless, deterministic slapstick timeline. It does not mutate or wake agents in the baseline habitat.

## Run the domain tests

From the repository root, with the sibling Gestures source checked out at `_dependencies/Gestures`:

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
```

The tests cover endpoint reversal, axis preservation for X/Y/Z, oversized-step reflection, stationary dogs, tick progression, identity validation, fox encounter beats and jump clearance, capture-vignette isolation, repeatable fox-walk evaluation, Gesture-to-quadruped channel mapping, and patrol numeric-boundary validation.

## Native Renderer → Visualize proof

`integrations/FoxesAndDogs.VisualizeProof` is the native frame producer. It advances the authoritative habitat in C#, captures 61 snapshots from tick 0 through tick 240, and exports each through the Workshop Renderer frame contract and Visualize's `VisualizerFrameSubmissionExporter`. The output includes:

- `frames.json`: source provenance, habitat summary, and ordered frame filenames.
- `frame-*.browser-submission.json`: versioned Visualize browser-submission envelopes.
- `foxes-and-dogs.svg`: CPU/SVG diagnostic artifact for the final frame.

The Pages workflow checks out the sibling Renderer, Visualize, FSM_API, ProtocolAi, and MicroBundleDomain repositories and runs this proof before publication. The Visualize-owned browser submission parser and WebGPU backend present the generated frames in `site/native-visualize/`. Browser playback only selects and submits precomputed frames; it does not simulate the animals.

The current presentation now uses procedural low-poly animal meshes: foxes have pointed ears, elongated muzzles, distinct eyes, four articulated limbs, and bushy two-part tails; dogs have separate body/head proportions, muzzles, ears, folded limbs, and resting tails. The shared `CanidGestureCatalog.FoxWalk` and `DogRest` are evaluated in C# and their named limb/head/tail rotations feed the rendered parts. One fox patrols on a separate lane that avoids the dogs; a second approaches, jumps over a sleeping dog, lands, and departs. The jump is a deterministic presentation trajectory, not a physics-certified contact/clearance result. The habitat page supports Left/Right keyboard frame stepping, a touch-friendly frame timeline, and deliberate single-frame stepping when reduced motion is requested. The Pages build runs Chromium acceptance against the generated 61-frame artifact at desktop and mobile widths. Detailed fur/textures, richer terrain, boundaries, natural dressing, lighting, camera navigation, and a live native frame stream remain follow-on work. No Three.js, Unity, or third-party scene engine is used.

## Architecture boundary

This project owns deterministic habitat state. Renderer owns observer-relative frame decisions; Visualize owns frame adaptation, browser submission serialization, and its WebGPU backend. StoryBuilder coordinates the visitor narrative and shared-world continuity; it does not own or duplicate the simulation. See `CAPTURE_VIGNETTE.md` for beat timing, ownership, and explicit implementation gaps.
