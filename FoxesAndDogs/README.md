# Foxes & Dogs habitat

This is the deterministic domain slice for the Foxes & Dogs habitat demonstration.

## Current behavior contract

- Sleeping dogs are stationary habitat entities with stable IDs and finite 3D positions.
- Each fox patrols exactly one configured world axis between inclusive minimum and maximum coordinates.
- The two coordinates outside the fox's patrol axis remain unchanged.
- Foxes reverse direction at the exact endpoints. Movement reflects unused distance, so a large step cannot overshoot or leave the patrol interval.
- The habitat advances in explicit fixed calls to `Step()` and exposes a monotonically increasing tick.
- Animal IDs are unique across dogs and foxes.

## Run the proof

From the repository root:

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
```

The tests cover endpoint reversal, axis preservation for X/Y/Z, oversized-step reflection, stationary dogs, tick progression, and identity validation.

## Architecture boundary

This project is domain logic only. It does not claim to provide a 3D renderer, browser runtime, camera, input system, physics engine, or Pages experience. The next presentation slice must use Workshop-owned Renderer, Visualize, interaction, and host capabilities. No Three.js, Unity, or third-party scene engine is permitted.

StoryBuilder coordinates the visitor narrative and shared-world continuity; it does not own or duplicate this simulation.
