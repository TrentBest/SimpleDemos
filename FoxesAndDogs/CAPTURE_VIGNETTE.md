# Foxes & Dogs — optional capture vignette contract

**Status:** deterministic domain-side presentation choreography; not yet a rendered cinematic, physical capture simulation, or deployed Pages experience.

## Separation from the baseline habitat

The baseline FoxesAndDogsHabitat remains unchanged: dogs are sleeping and stationary, and foxes patrol their configured straight axis. The capture vignette is an independent, opt-in presentation timeline. Evaluating it does not wake dogs, move habitat agents, change the habitat tick, resolve contact, or assert a physical capture.

## Authored beat sequence

| Order | Beat | Presentation contract |
|---:|---|---|
| 1 | Dog reaches into cloud | Forelimb reach increases while the fox remains obscured. |
| 2 | Dust-cloud scuffle | A compact cloud hides the fox and shakes using a deterministic bounded pulse. |
| 3 | Cartoon reveal | Cloud clears; fox is visible with cartoon X eyes. |
| 4 | Dog releases fox | The dog withdraws; fox remains a stylized, non-graphic cartoon figure. |
| 5 | Tombstone manifests | Tombstone progress eases from zero to one. |
| 6 | Angel fox ascends | Angel-rise progress eases upward; the sequence completes at its fixed duration. |

The total authored duration is 10 seconds. FoxCaptureVignette.Evaluate(TimeSpan) is stateless: identical elapsed times produce identical FoxCaptureFrame values, so replay and seeking do not depend on frame history.

## Domain and integration ownership

- **SimpleDemos:** beat identity, order, timing, deterministic normalized presentation values, and separation from baseline habitat state.
- **Gestures:** reusable articulated motion procedures and pose evaluation for fox/dog limb movement. The consumer adapter maps those outputs onto each creature's own rig/topology; no universal humanoid skeleton is assumed.
- **Physics / host:** actual contact, collision, achieved movement, and any capture/release outcome. The current vignette does not simulate these.
- **Renderer / Visualize:** manifestation, camera-relative presentation, scene effects, and output surfaces.
- **StoryBuilder:** canonical scene identity, opening cinematic, narrative continuity, visitor-facing framing, and replay/skip/caption path.

## Gestures consumer adapter

SimpleDemos now references the Workshop Gestures source project in CI and includes a consumer-side QuadrupedRigMap / QuadrupedGestureAdapter. The map explicitly binds Gesture named transform channels to the subset of quadruped parts supported by a particular fox or dog rig. The adapter projects GestureEvaluator output (EvaluatedPose) into that map and fails clearly when a declared channel is absent. It does not require every listed part, infer a skeleton, solve IK, or claim that a real fox/dog asset is already rigged. Tests use a small deterministic named-channel walk fixture.

The concrete upstream contracts used are GestureDefinition, GestureKeyframe, PoseTransform, GestureEvaluator.Evaluate, EvaluatedPose, and (for host-controlled sequencing) GesturePlayback / GestureSequencePlayback. The latter lifecycle objects accept caller-supplied elapsed deltas and support pause, resume, and cancellation.

## Current technical boundary

Gestures documents a deterministic CPU reference evaluator for procedure/keyframe progression and evaluated pose output. Its own documentation explicitly does not claim a complete animation system, production IK, physical contact solver, or live controller acquisition. The first integration should therefore prove the exact procedure definition/evaluator API and a consumer-side quadruped topology adapter before claiming articulated fox/dog animation.

Visualize currently exposes immutable scene snapshots and observer-specific frame creation from manifestation commands. Its projection contract separates source rectangles and host-owned screen/world projection targets; this alone is not evidence of a complete mesh-based 3D habitat renderer. Renderer/Visualize integration must be grounded in the actual supported host/rendering path, not inferred from project references.

## Verification

```powershell
dotnet test FoxesAndDogs.Tests/FoxesAndDogs.Tests.csproj --configuration Release
```

The tests cover beat order, dust-cloud occlusion and deterministic shake, reveal/release/tombstone/angel milestones, clamping and negative-time rejection, and invariance of the baseline habitat.

## Not yet delivered

- Mapping an authored fox/dog asset's actual rig topology to the consumer-side quadruped map; the generic adapter and fixture are implemented, but production assets are not yet mapped.
- Physical chase/capture scenario and host/Physics contact outcome.
- Renderer/Visualize native 3D scene manifestation.
- StoryBuilder-approved opening cinematic manifest.
- Browser/mobile/reduced-motion acceptance.
- Pages artifact and deployment.

A passing domain test is not a Pages artifact or deployment.
