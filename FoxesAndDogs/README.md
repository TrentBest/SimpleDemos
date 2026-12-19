# Foxes & Dogs habitat

This is the deterministic domain slice for the Foxes & Dogs habitat demonstration.

## Current behavior contract

- Sleeping dogs are stationary habitat entities with stable IDs and finite 3D positions.
- Each fox patrols exactly one configured world axis between two inclusive endpoints.
- The two coordinates outside the fox's patrol axis remain unchanged.
- Foxes reverse direction at the exact endpoints. Movement reflects unused distance, so a large step cannot overshoot or leave the patrol interval.
- The habitat advances in explicit fixed calls to Step() and exposes a monotonically increasing tick.
- Animal IDs are unique across dogs and foxes.
- QuadrupedGestureAdapter projects named transforms from the Workshop Gestures EvaluatedPose onto an explicit consumer-owned rig map; it does not impose a universal skeleton.
- FoxesAndDogsGestureFixtures supplies a deterministic, stylized fox-walk reference procedure with axial, head, fore/hind paw, and segmented-tail channels. It is a consumer fixture, not a canonical species ontology, production gait, or asset-rig definition.
- The optional FoxCaptureVignette is a separate, stateless, deterministic 10-second slapstick timeline. It describes the dog reach, obscuring dust-cloud scuffle, cartoon X-eye reveal, release, tombstone manifestation, and angel-fox ascent. It does not mutate or wake agents in the baseline habitat.

## Run the proof

From the repository root:

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
```

The tests cover endpoint reversal, axis preservation for X/Y/Z, oversized-step reflection, stationary dogs, tick progression, identity validation, the optional capture vignette's deterministic beat sequence and baseline-state isolation, repeatable fox-walk procedure evaluation, Gesture-to-quadruped channel mapping, and patrol numeric-boundary validation.

## Architecture boundary

This project provides deterministic domain logic and authored presentation timing. It does not yet provide a 3D renderer, browser runtime, camera, input system, physics engine, browser runtime, camera, input system, physics engine, quadruped asset/rig topology, or Pages experience. The next presentation slice must use Workshop-owned Renderer, Visualize, interaction, Gestures, and host capabilities. No Three.js, Unity, or third-party scene engine is permitted.

StoryBuilder coordinates the visitor narrative and shared-world continuity; it does not own or duplicate this simulation. See CAPTURE_VIGNETTE.md for beat timing, ownership, and explicit implementation gaps.
