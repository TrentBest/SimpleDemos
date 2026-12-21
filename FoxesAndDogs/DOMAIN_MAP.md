# Foxes & Dogs — domain map

## Runtime ownership

| Component | Owns | Explicit boundary |
|---|---|---|
| `FoxesAndDogsHabitat` | Fixed-step tick, stable animal identities, bounded-axis patrol fox, stationary sleeping dogs | No host pacing, renderer state, or collision solver |
| `FoxJumpEncounter` | Deterministic approach → jump → land → depart presentation trajectory for the encounter fox | Scripted C# trajectory only; not Physics contact, collision, or achieved-clearance evidence |
| `CanidGestureCatalog` (Gestures sibling) | Reusable fox-walk and dog-rest reference procedures | Does not own this habitat's asset topology or world movement |
| `QuadrupedGestureAdapter` | Consumer-owned named-channel-to-part mapping | Does not impose a universal skeleton or solve IK |
| Native proof producer | Evaluates shared Gesture poses, builds procedural animal meshes, creates Renderer frames, exports Visualize submissions | C# owns snapshot generation; this is not a live stream |
| Renderer | Scene draw commands and frame provenance | Does not own animal behavior or Gesture semantics |
| Visualize | Geometry/material resources, SVG diagnostic, browser submission and WebGPU backend | Browser only presents precomputed C# snapshots |
| StoryBuilder | Canonical scene/beat identities, opening script, visitor journey, captions and continuity | Does not duplicate simulation or claim physical outcomes |
| Physics / host | Future contact, collision and achieved physical movement | No such physical jump result is currently claimed |

## Scene roles

- **Independent patrol fox:** follows the configured X-axis route on the rear lane, spatially separated from the dog encounter area.
- **Encounter fox:** approaches the first sleeping dog, follows the deterministic jump arc, lands, and departs.
- **Sleeping dogs:** remain stationary and asleep throughout the baseline and jump demonstration.
- **Optional capture vignette:** remains a separate, opt-in slapstick timeline; it does not mutate baseline habitat state.

## Presentation model

The native producer creates indexed ellipsoid, box, and pointed-ear meshes. Fox silhouettes use upright ears, long muzzles, eyes, four legs, and a bushy two-part tail. Dog silhouettes use different body/head proportions, ears, muzzle, folded legs, and tail. Shared `FoxWalk` and `DogRest` procedures are evaluated in C#; named head, limb, and tail rotations are applied to the consumer's parts. This is a low-poly procedural proof, not a finished fur/texture asset pipeline.

The Pages artifact contains 61 precomputed snapshots (tick 0 through 240, stride 4). The browser loads those snapshots and submits them through Visualize's WebGPU host; it does not evaluate the domain, Gesture procedures, or jump trajectory.

## Verification

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
dotnet build integrations/FoxesAndDogs.VisualizeProof/FoxesAndDogs.VisualizeProof.csproj --configuration Release
```

The Pages publication gate additionally validates two fox roles, two dogs, the jump apex, the final Renderer part-draw count, all expected snapshots, and the Visualize runtime assets.

## Remaining work

- Rich terrain, boundaries, natural dressing, materials, and lighting.
- Full parented articulated rig definitions and richer per-joint pose projection.
- A shared canid leap/tuck/landing Gesture procedure; the current jump root trajectory and tuck pose are consumer-owned.
- StoryBuilder-authored, versioned opening/beat manifest and captions.
- Physics-backed contact/clearance only if a future scenario requires actual interaction.
- Browser/mobile/reduced-motion/keyboard/touch acceptance for the animal scene.
- Live native frame streaming and host navigation.
