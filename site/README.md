# SimpleDemos gallery and native habitat preview

The gallery is the visitor-facing index into authoritative Workshop source, reproducible commands, Actions evidence, and explicitly stated limitations. The domain repositories remain the owners of implementation semantics and tests. The [experience brief](../docs/EXPERIENCE_BRIEF.md) records the visitor journey, station boundaries, evidence vocabulary, and StoryBuilder handoff.

## Local validation

From the repository root:

```bash
python tools/validate-pages.py site
```

The validator checks the gallery entry point, nine station records, owner/proof metadata, explicit HTTPS destinations plus the approved local native-habitat route, reduced-motion and visitor-navigation language, and the Visualize host contract. In a generated Pages artifact it also checks provenance metadata.

## Native Foxes & Dogs preview

The Pages workflow checks out the current Workshop Gestures, Renderer, Visualize, FSM_API, ProtocolAi, and MicroBundleDomain sources alongside SimpleDemos. It then:

1. Runs the Foxes & Dogs .NET 10 domain tests.
2. Builds and runs `integrations/FoxesAndDogs.VisualizeProof`.
3. Advances the deterministic C# habitat and exports 61 precomputed Renderer → Visualize browser-submission frames, plus a CPU/SVG diagnostic and frame manifest. Each final snapshot contains 69 Renderer draws for the ground and the animal parts.
4. Copies Visualize's browser submission parser and WebGPU backend into `site/native-visualize/`.
5. Validates and publishes the complete Pages artifact on every successful `development` push.

Open the [native habitat preview](./native-visualize/) over HTTPS or localhost. Two foxes and two sleeping dogs now appear as distinct low-poly animals. Pointed fox ears, long muzzles, bushy tails, dog ears, bodies, and folded limbs replace the generic cuboids. C# evaluates the shared `FoxWalk` and `DogRest` Gestures and projects their named pose rotations into the animal parts. One fox patrols independently; another follows a deterministic approach/jump/land/depart arc over a sleeping dog. The jump is a scripted presentation path, not a physics or collision claim. The browser presents precomputed C# frames; it does not simulate animal movement. Detailed fur/textures, richer terrain and habitat dressing, camera/input polish, and a live native snapshot stream remain future work.

## Publication boundary

Validated pushes to `development` are automatically published through the pinned CiAi reusable Pages workflow; pull requests never publish. Manual dispatch remains available for an explicit redeploy and still requires `deploy=true` on `development`. The generated `build.json` identifies the exact source ref/SHA and artifact-producing workflow run. A successful gallery build is not evidence of a capability beyond the tests and artifacts it actually produced.

This is a static Pages experience with a WebGPU frame host, not a hosted runtime for WPF applications or live simulation servers.
