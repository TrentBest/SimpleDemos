# SimpleDemos Experience Brief

**Experience:** The Gauntlet — Demonstration Gallery  
**Owner:** SimpleDemos  
**Narrative coordinator:** StoryBuilder  
**Branch:** `development`  
**Role:** Workshop proving grounds: a visitor can inspect bounded demonstrations, follow each claim to its owning source, and distinguish illustration, execution, comparison, and provider evidence.

## Promise

Enter the proving grounds. Each station presents a focused question about a Workshop capability, points to the implementation or evidence that owns the answer, and states what the observation does—and does not—prove.

SimpleDemos is an evidence gallery, not a replacement for the domain repositories and not a claim that every station is a hosted interactive runtime.

## Visitor journey

1. **Threshold — arrive at the Gauntlet.** The Workshop identity and gallery purpose are immediately visible, with routes back to WebPage and StoryBuilder.
2. **Choose a station.** The current gallery groups examples around state behavior, execution, composition, simulation, presentation, concurrency, semantic interaction, and governance.
3. **Inspect the proof.** Follow the station to source, deterministic fixtures, reproducible commands, pull requests, or exact Actions runs.
4. **Read the boundary.** Distinguish browser illustration from C# execution; source comparison from general equivalence; artifact build from deployment; and navigation from integration.
5. **Passage to the owner.** Continue to the repository that owns the implementation, then return through the Workshop's shared navigation.

## Next experience evolution — first-person Gauntlet

The nine-station static gallery remains the honest evidence index and accessible fallback. A first CSS-3D walk-mode prototype now makes the proving-ground metaphor explorable as a corridor of perspective bays; the next iteration should deepen the scene, spatial cues, and browser acceptance rather than reverting to a generic card grid.

- **Arrival:** a short, repository-specific, silent cinematic establishes the Gauntlet as the Workshop proving ground. Provide Enter, Skip, and Replay; never autoplay sound or trap the visitor.
- **Navigation:** use a first-person corridor with distinct demonstration bays. WASD and arrow keys move; left-click inspects the focused bay or terminal; Escape releases pointer capture or closes the active inspection layer.
- **Interaction:** each bay exposes its question, owning repository, evidence class, exact source/run identity, and explicit limits. Inspection must not imply that a linked proposal is merged or that a build artifact is deployed.
- **Diegetic presentation:** station labels, status, and evidence appear as in-world terminals/projections. Keep a readable accessible station index and keyboard/touch alternatives available without requiring movement.
- **Accessibility:** respect reduced motion, preserve visible focus, provide a no-audio path, and keep the essential experience usable on narrow screens.
- **Technical truth:** SimpleDemos owns its scene and station interactions; StoryBuilder coordinates narrative continuity; Renderer/Visualize integration is claimed only after the actual source path and its validation are present.

A first-person walk-mode prototype now accompanies the static gallery. It presents the nine stations as a CSS-3D corridor; WASD/arrow keys advance or retreat between bays, left-click or native keyboard activation opens a diegetic inspection terminal, Escape exits, and touch-friendly Previous/Next controls remain available. This is presentation navigation only: it is not a simulation, game-world physics, pointer-locked FPS camera, or Renderer/Visualize integration. The static evidence index remains the accessible fallback.

## What exists now

- A silent, visitor-controlled Gauntlet arrival with Observe / Trace / Challenge beats, explicit Enter and Skip controls, a Replay control, Escape handling, focus containment, and reduced-motion support.
- A repository-owned CSS-3D walk-mode corridor with keyboard/touch bay navigation, left-click/Enter station inspection, an Escape exit, and a readable static fallback. Movement is explicitly presentation-only.
- A nine-station, responsive static gallery at `site/index.html`.
- A compiled FSM_UserIO development-source consumer with deterministic keyboard/pointer fixture adapters, host-owned accept/reject policy, correlation-preserving feedback, and a CI proof manifest recording the exact dependency SHA.
- A station-07 diegetic signal translator in the browser inspection terminal, illustrating keyboard/pointer convergence, correlation, host feedback, and the absence of execution. It is a separate browser teaching model, not the .NET assembly or live transport.
- A pinned Playwright Chromium acceptance workflow that exercises the nine-station index, reduced motion, first-person bay navigation, station-07 semantic terminal, keyboard/pointer convergence, Delete rejection, Escape exits, mobile static index, and uncaught page errors.
- A no-network structural validator at `tools/validate-pages.py`.
- A Pages workflow that assembles `site/`, emits `build.json` with source/ref/SHA/workflow/run/attempt provenance, validates the generated record's schema, SHA, run identity, and repository-scoped URL, and uploads it.
- A small provenance reader in the gallery that consumes the producer's camelCase `build.json` contract (`sourceRef`, `sourceSha`, `runId`, `runAttempt`, `runUrl`) when served from Pages and links to the artifact-producing Actions run. The static validator checks the browser/producer field contract; the Pages artifact validator also parses and validates the generated record.
- A separate, explicit manual deployment gate: only a `workflow_dispatch` on `development` with `deploy=true` invokes the pinned CiAi reusable deployment workflow.

## Foxes & Dogs habitat — domain implementation slice

The separate `FoxesAndDogs` .NET 10 project owns deterministic habitat state: bounded-axis fox patrol, stationary sleeping dogs, and a fixed-step tick. A second C# `FoxJumpEncounter` sequence presents an approach → jump → land → depart arc over one sleeping dog. One fox remains on an independent patrol lane away from the dogs; the second is the encounter fox. The jump is a scripted presentation trajectory, not a Physics/collision or achieved-clearance claim.

The native proof now evaluates shared Gestures `FoxWalk` and `DogRest` procedures in C#, projects their named head/limb/tail rotations into procedural low-poly animal parts, builds Renderer frames, and exports Visualize browser-submission snapshots. The foxes have pointed ears, long muzzles, eyes, four limbs, and bushy tails; dogs have distinct body/head proportions, ears, muzzles, folded limbs, and tails. The browser only presents precomputed C# frames. See [FoxesAndDogs/DOMAIN_MAP.md](../FoxesAndDogs/DOMAIN_MAP.md) for ownership and limitations. StoryBuilder #64 owns canonical beat identities and visitor continuity; SimpleDemos #15 owns habitat state and the scripted encounter; Gestures #47 coordinates reusable canid motion. Detailed terrain/materials, a shared leap Gesture, full parented rig resolution, Physics-backed contact, and a live native stream remain future work.

## Evidence vocabulary

| Status | Meaning in this experience |
|---|---|
| Implemented | The gallery, validator, provenance record generation/consumption, and gated artifact workflow exist in the identified source revision. |
| Partial | The nine stations link to a mixture of reproducible source/CI evidence, explanatory documents, and proposals; they are not nine embedded live applications. |
| Unverified | Public Pages availability, browser acceptance on the deployed host, and every linked destination's current availability must be checked separately. |
| Not claimed | A successful Pages artifact build does not prove domain feature completeness, live integration, package publication, or deployment. |

## Evidence ledger checkpoint

The visible evidence ledger is pinned to these exact, independently inspected Actions runs:

- [Pages artifact build #15](https://github.com/TrentBest/SimpleDemos/actions/runs/47954045865) uploaded artifact `github-pages` (ID `16120071735`) from site/validator source `b560db2`; its deployment job was skipped.
- [Gallery Validation #39](https://github.com/TrentBest/SimpleDemos/actions/runs/47954775754) passed.
- [CiAi live-run observer #187](https://github.com/TrentBest/SimpleDemos/actions/runs/47954775693) passed.
- [FSM_COS comparison validation #55](https://github.com/TrentBest/SimpleDemos/actions/runs/47954775737) passed.
- [Sith Policy #117](https://github.com/TrentBest/SimpleDemos/actions/runs/47954775881) failed closed because four noncanonical branches remain; no branch cleanup was performed.

The gallery validator pins these five evidence URLs and rejects the superseded run identifiers previously embedded in the page. When refreshing this ledger, inspect the replacement Actions runs first, then update the page, validator, and this brief together. The evidence-ledger refresh is committed in site revision `b3a3f53` and validator revision `e3dff83`. The refreshed exact source `e3dff83a95b5f5df36ecba0ac20b8d0107f50c73` passed Gallery Validation [#43](https://github.com/TrentBest/SimpleDemos/actions/runs/47967157713), CiAi observer [#191](https://github.com/TrentBest/SimpleDemos/actions/runs/47967157701), and Pages artifact build [#18](https://github.com/TrentBest/SimpleDemos/actions/runs/47967158224); the Pages artifact `github-pages` ID `16126506269` was uploaded. The deployment job was skipped. Sith Policy [#121](https://github.com/TrentBest/SimpleDemos/actions/runs/47967157700) failed closed because the four noncanonical branches remain. No public deployment is claimed.

## Latest implementation checkpoint — 2026-12-08

The visitor gallery now exposes an **OWNER** and **PROOF** line on each of its eight station cards. The validator requires exactly eight stations and exactly eight ownership/proof metadata blocks. The [technical guide](../demonstrations/README.md) has been reordered to match the visitor station sequence and now records the owning authority, evidence class, and explicit limitation for every station.

The Drone Construction card and guide now point to the verified [showcase run #10](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515), replacing the obsolete run link. The guide preserves the distinction between Experiences simulation state, Renderer representation policy, and Visualize / GUI.SVG presentation. The CiAi guide's configured target [run #3](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/40027841199) was independently checked as completed successfully.

Latest verified site/validator artifact at this checkpoint: [Pages run #22](https://github.com/TrentBest/SimpleDemos/actions/runs/47982118579), artifact `github-pages` ID `16132948380`; build passed and deploy was skipped. Exact-head [Gallery Validation #53](https://github.com/TrentBest/SimpleDemos/actions/runs/47982125167) passed. [CiAi observer #201](https://github.com/TrentBest/SimpleDemos/actions/runs/47982125003) and [FSM_COS comparison validation #56](https://github.com/TrentBest/SimpleDemos/actions/runs/47967780606) passed. [Sith Policy #131](https://github.com/TrentBest/SimpleDemos/actions/runs/47982125052) failed closed; the four noncanonical branches remain `FSM_COS`, `FSM_NN`, `feature/ontology-paces`, and `work/minesweeper-playable-wpf`. No branch cleanup was performed. No deployment is claimed.

The visible evidence ledger and validator now pin these five exact run URLs, including the current-head Gallery Validation, CiAi observer, and fail-closed policy result. The Pages artifact dynamically exposes its own exact build provenance through `build.json`; the static fallback link is a known verified artifact, not a deployment assertion.

## Station ownership and proof contract

The gallery now renders an owner/proof line on every card. The distinction is intentional: SimpleDemos curates the evidence path, while the owning repositories remain authoritative for implementation truth.

| Station | Authority | Visitor-facing proof label | Explicit limit |
| --- | --- | --- | --- |
| Fox & Sleeping Dog | FSM_API semantics; SimpleDemos illustration | Browser model only | Not runtime execution |
| Real FSM execution | FSM_API | Executable C# trace | One sample and bounded trace |
| Direct vs. FSM_COS | FSM_API + FSM_COS | Bounded equivalence | No universal equivalence or performance claim |
| Drone Construction | Experiences simulation; Renderer / Visualize / GUI.SVG presentation | Snapshot replay + CPU/SVG artifact | Not a hosted app, GPU proof, or 100,000-agent result |
| One Snapshot, Three Views | Visualize / Renderer / GUI presentation adapters | Offline fixture; live API separate | No live API call in CI and no GPU claim |
| Independent FSM groups | FSM_API runtime contract; SimpleDemos experiment | Fixed-workload timing observations, per-worker callback correctness gates, per-trial FSM cleanup, and raw CSV/error evidence | Does not establish general thread safety or portable performance |
| Semantic Interaction | FSM_UserIO semantic contracts; SimpleDemos fixture adapter and host policy | Compiled .NET consumer with deterministic accept/reject and correlation checks; exact dependency SHA recorded by CI | No live browser transport, native device acquisition, FSM_UserIO authorization, or domain side effect |
| CiAi live run | CiAi observer; SimpleDemos workflow | Read-only provider observation | No LLM decision or autonomous action |

The Drone Construction guide now points to verified showcase run [#10](https://github.com/TrentBest/SimpleDemos/actions/runs/47938774515), rather than the superseded run link. The CiAi guide's configured target [run #3](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/40027841199) was independently checked as completed successfully.

## Station boundaries

- **Fox and Sleeping Dog:** browser illustration of state-driven behavior, not the C# FSM runtime.
- **Real FSM execution:** points to the C# sample and trace recipe; execution must be performed through the documented command/workflow.
- **Direct vs. FSM_COS:** bounded deterministic comparison, not a universal performance or equivalence claim.
- **Drone Construction:** snapshot/replay and presentation evidence must remain distinct from live simulation and renderer integration. The renderer proof consumes the authoritative Experiences snapshot through Renderer → Visualize → GUI.SVG using the source-mode FSM_API, ProtocolAi, and MicroBundleDomain dependency graph. Its current bounded presentation selects one individual agent, represents two other agents as aggregates, and adds three explicitly illustrative scenario overlays; those overlays are not simulation state. The workflow validates these semantics from the generated manifest. Each showcase job carries a source-provenance sidecar with exact resolved SHAs for every checked-out repository; the requested `development` ref alone is not an immutable reproduction identity.
- **One Snapshot, Three Views:** deterministic offline fixture demonstrates adapter/presentation paths, not a live weather service.
- **Concurrency experiment:** concurrent updates are limited to the tested, already-created independent groups; each worker's expected callback count is checked separately and recorded in the raw CSV. FSM processing groups are removed after each trial, and escaped task exceptions are recorded as failed trials. The station does not claim general FSM_API thread safety or a performance advantage.
- **Semantic Interaction:** FSM_UserIO owns source-neutral values; SimpleDemos owns fixture adapters and its example host policy. `Act` describes a capability and grants no authority. The browser corridor is not connected to the .NET process. The published Alpha 1 package remains the earlier intent-only baseline; expanded contracts are consumed from development source.
- **CiAi live run:** provider observation evidence, not autonomous authorization or arbitrary execution.

## Ecosystem placement

- **WebPage** is the Workshop front door.
- **StoryBuilder** is the Archive and coordinates the shared visitor route and narrative vocabulary.
- **SimpleDemos / The Gauntlet** is the proving ground: inspectable examples and evidence.
- **CiAi** owns evidence-led workflow governance and the reusable Pages deployment step.
- Each domain repository remains authoritative for its implementation, tests, package state, and technical claims.

A link between destinations is navigation, not proof of a package dependency or runtime integration.

## Additional proposal shelf — Semantic Bundle Resolution

The [OntologyPaces proposal in PR #2](https://github.com/TrentBest/SimpleDemos/pull/2) remains available for review but is not one of the eight current Gauntlet stations. It explores readable manifest keys, ProtocolAi symbol IDs, Ontology semantic addresses, physical artifact IDs, integrity checks, local caching, and a compiled-materializer probe against the real FSM_COS materializer.

This proposal demonstrates distinct identity layers and a compiled fixture materialized through the real assembly materializer. It does not prove an end-to-end repository retrieval, cache verification, materialization, and FSM_COS catalog-resolution path. Transport remains deterministic/in-memory; Azure storage and AnyApp's compiled-in catalog are not connected.

## Experience acceptance

- The first screen opens with the Gauntlet identity and a silent, skippable threshold; visitors can choose the CSS-3D walk mode or use the static evidence index.
- The arrival has explicit Enter, Skip, and Replay controls; it never autoplays sound or traps the visitor behind a timed sequence.
- Every station has a named subject, evidence destination, and honest classification.
- The gallery works without audio and supports keyboard focus, responsive layouts, and reduced motion.
- The generated artifact contains a valid provenance record matching the documented camelCase schema; the served page reads that exact source SHA and run URL.
- The validator rejects missing provenance wiring, stale hard-coded evidence identifiers, missing stations, and non-HTTPS external destinations. The one local `build.json` link is explicitly allowed.
- The publication gate remains separate from build validation and requires explicit manual authorization.

## Coordination references

- [StoryBuilder ecosystem narrative charter](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md)
- [StoryBuilder Pages experience contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md)
- [StoryBuilder repository experience roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md)
- [SimpleDemos Pages workflow](../.github/workflows/pages.yml)


## Latest exact-head evidence refresh — 2026-12-08

On SimpleDemos `development` head `83403d550577c876e8fe292dbe58023de1657862`:

- Gallery Validation [#56](https://github.com/TrentBest/SimpleDemos/actions/runs/47982260480) passed.
- CiAi live-run observer [#204](https://github.com/TrentBest/SimpleDemos/actions/runs/47982260401) passed.
- Sith Policy [#134](https://github.com/TrentBest/SimpleDemos/actions/runs/47982260421) failed closed because the four noncanonical branches remain; no deletion was performed.
- Pages artifact build [#24](https://github.com/TrentBest/SimpleDemos/actions/runs/47982255918) passed and uploaded artifact `github-pages` ID `16133581242`; deployment was skipped.

The static ledger and its validator now pin the current verified Gallery, CiAi, and policy runs. The next Pages artifact build validates that refreshed ledger. A hosted route, deployment, or public browser acceptance is still not claimed.

## Continuation checkpoint — 2026-12-08, development head `2e6e294a93e78bc49981cb70b9aabfd6878a7ad1`

The current exact-head verification is:

- [SimpleDemos CI #88](https://github.com/TrentBest/SimpleDemos/actions/runs/47985240443) passed the solution restore/build, Minesweeper domain tests, REST presentation checks, Physics water-surface proof, and bounded multithreaded correctness smoke test. The Visualize integration build now checks out the required FSM_API source repository alongside Visualize.
- [Gallery Validation #65](https://github.com/TrentBest/SimpleDemos/actions/runs/47985240308) passed on this exact head.
- [CiAi live-run observer #209](https://github.com/TrentBest/SimpleDemos/actions/runs/47985240240) passed on this exact head.
- [Sith Policy #145](https://github.com/TrentBest/SimpleDemos/actions/runs/47985240442) failed closed on this exact head because the repository has six branches rather than the required two.
- [Pages artifact build #26](https://github.com/TrentBest/SimpleDemos/actions/runs/47982407993) passed and uploaded `github-pages` artifact ID `16133626381` from source SHA `2c591330e4b4f665e9e19749b8f6631d8509d0c5`. This artifact predates the current exact head; deployment was skipped. Do not describe it as a build of `2e6e294` or as a live Pages deployment.

### Branch and proposal review — no automatic cleanup

The live branch inventory is:

| Branch | Current relationship | Disposition |
|---|---|---|
| `development` | Active integration branch; current head above | Keep |
| `master` | Published snapshot / canonical release line | Keep |
| `feature/ontology-paces` | Open draft PR [#2](https://github.com/TrentBest/SimpleDemos/pull/2); 46 commits; not mergeable; end-to-end repository-to-materializer-to-FSM_COS proof remains incomplete | Preserve pending explicit proposal decision |
| `work/minesweeper-playable-wpf` | Open draft PR [#12](https://github.com/TrentBest/SimpleDemos/pull/12); 15 commits; mergeable, but PR-specific validation is outstanding and the branch is not integrated | Preserve pending review and exact-head validation |
| `FSM_COS` | Noncanonical branch; no matching open PR surfaced in the current open-PR inventory | Candidate for owner review; do not delete automatically |
| `FSM_NN` | Noncanonical branch; no matching open PR surfaced in the current open-PR inventory | Candidate for owner review; do not delete automatically |

Draft PR [#11](https://github.com/TrentBest/SimpleDemos/pull/11) still proposes reconciling `master` into `development`; it is unmergeable and remains diagnostic. Do not merge it without reviewing the complete history and conflicts. The two open feature proposals remain separate from the active integration baseline.

The next engineering slice is deliberately small: finish PR #12's review and PR-specific checks, then decide whether the ontology proof is ready to continue or should remain a clearly labeled proposal. Keep the eight-station Gauntlet honest and easy to enter; do not turn its simple demonstrations into claims of hosted applications or unverified integrations. Refresh the Pages artifact from the current exact head before any deployment decision. StoryBuilder's [repository experience roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md) already records this exact SimpleDemos checkpoint and preserves the split between StoryBuilder's shared narrative coordination and SimpleDemos' evidence ownership.

### Documentation-only continuation — exact head `0df682a345558620883863ca01eaed712bcdf251`

The evidence brief itself was updated on this head. [Gallery Validation #68](https://github.com/TrentBest/SimpleDemos/actions/runs/48003892305) and [CiAi observer #210](https://github.com/TrentBest/SimpleDemos/actions/runs/48003892377) both passed on the exact documentation commit. [Sith Policy #148](https://github.com/TrentBest/SimpleDemos/actions/runs/48003892394) again failed closed on the six-branch inventory. The full solution and domain checks remain from [SimpleDemos CI #88](https://github.com/TrentBest/SimpleDemos/actions/runs/47985240443) on parent implementation head `2e6e294`; this follow-up changes only the evidence brief. The Pages artifact remains #26 from `2c59133`, with deployment skipped. A new Pages artifact from `0df682a` is still required before the current source can be presented as the latest Pages build.


## Ownership handoff and focus reset — 2026-12-09

Minesweeper overlaps with GitHackforFun's existing 3D Minesweeper work. The newer deterministic, host-independent domain, focused tests, and proposed WPF host have been offered to that repository for review in [GitHackforFun issue #5](https://github.com/TrentBest/GitHackforFun/issues/5). SimpleDemos has paused further Minesweeper feature work; its source remains intact and PR #12 remains open/unmerged pending an explicit ownership decision. No files were transferred, no PR was merged, and no branch was deleted.

The Gauntlet's station 06 is now **FSM Concurrency & Lifecycle Lab**. Its visitor card, technical guide, and repository README describe the same five-scenario runner: serial shared-group updates, concurrent independent groups, repeated serial create/enter/update/exit/destroy cycles, and two non-FSM controls. The CSS-3D corridor and WASD/arrow presentation navigation are implemented over the accessible static evidence index; this is not a physics-backed FPS or Renderer integration.

The development updates for this focus reset are:
- Site station replacement: [4e2b5d4](https://github.com/TrentBest/SimpleDemos/commit/4e2b5d453d91eb7527a2bbfb574e33d0d196f99f)
- Station guide alignment: [18f53f5](https://github.com/TrentBest/SimpleDemos/commit/18f53f59f1e441f2a10c18b357c6ceca50b51e08)
- README ownership note: [1a9d736](https://github.com/TrentBest/SimpleDemos/commit/1a9d73659ce89754c1845b6409bc19d0e126a632)

Next: implement the first-person Gauntlet scene while preserving the static accessible evidence index, then refresh the validator and artifact provenance against the exact source revision. Do not publish or deploy without the separate explicit authorization.


## Exact-head evidence — 2026-12-09, source `77cfcc5dafde6af54e6f4f9187a2d4719eb30a6c`

- [Gallery Validation #79](https://github.com/TrentBest/SimpleDemos/actions/runs/48222543516) passed against the exact source head.
- [CiAi live-run observer #218](https://github.com/TrentBest/SimpleDemos/actions/runs/48222543065) passed against the exact source head.
- [Pages artifact build #29](https://github.com/TrentBest/SimpleDemos/actions/runs/48222543210) passed and uploaded `github-pages` artifact [16246941086](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16246941086) from this exact source SHA. The run was a push-triggered build; the manual deploy gate did not run. This is an artifact build, not a public deployment.
- [Sith Policy #161](https://github.com/TrentBest/SimpleDemos/actions/runs/48222543118) failed closed because the repository still has six branches, including the four noncanonical branches `FSM_COS`, `FSM_NN`, `feature/ontology-paces`, and `work/minesweeper-playable-wpf`. No branches were deleted.

The artifact contains the updated eight-station index, with station 06 reassigned from Minesweeper to the bounded concurrency experiment. The first-person navigation remains the next implementation slice; the current artifact is still the static evidence gallery with the silent arrival threshold.


## Walk-mode implementation checkpoint — 2026-12-09

The Gauntlet now has a lightweight, dependency-free CSS-3D corridor prototype. Station cards become perspective bays, keyboard movement advances/retreats through the station sequence, click/Enter opens a station terminal with its owner/proof summary and source link, Escape exits the walk mode, and Previous/Next controls provide a touch-friendly route. The prototype is deliberately not described as a physics-backed FPS or renderer integration. It is a presentation/navigation layer over the same eight evidence stations.

The implementation is in [site commit `a3db21e`](https://github.com/TrentBest/SimpleDemos/commit/a3db21e08542c2e4321d9e2c3d5c73313f2c47f5), with the follow-up keyboard/fallback correction in [site commit `76d34ae`](https://github.com/TrentBest/SimpleDemos/commit/76d34aea9ada1886787a31be18ac2c02a4c8a28e) and structural contract in [validator commit `3c7a4b5`](https://github.com/TrentBest/SimpleDemos/commit/3c7a4b5d91fa32c1aab0419374aca3233a505175). The static validator and artifact assembly passed; no real-browser acceptance test has yet been run.

Exact-head evidence for source `3c7a4b5d91fa32c1aab0419374aca3233a505175`:
- [Gallery Validation #85](https://github.com/TrentBest/SimpleDemos/actions/runs/48223333113) passed.
- [CiAi observer #224](https://github.com/TrentBest/SimpleDemos/actions/runs/48223333149) passed.
- [Pages artifact build #34](https://github.com/TrentBest/SimpleDemos/actions/runs/48223333696) passed and uploaded artifact [16246742663](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16246742663). Its deployment job was skipped; this is not a public deployment.
- [Sith Policy #167](https://github.com/TrentBest/SimpleDemos/actions/runs/48223333155) failed closed because the six-branch inventory still contains four noncanonical branches. No branch was deleted.


## Keyboard-focus correction and current artifact — 2026-12-09

A final walk-mode correction keeps keyboard focus synchronized with the active bay after WASD/arrow movement, so Enter activates the bay the visitor is actually viewing. The touch Previous/Next buttons retain their own focus while operating. The gallery validator now passes with eight stations and 19 HTTPS links.

Exact site/validator source: `4c414b59207f6bf1148c02951a0ce44f946b654d`.
- [Gallery Validation #89](https://github.com/TrentBest/SimpleDemos/actions/runs/48223825907) passed; validator output confirms eight stations, 19 HTTPS links, and the provenance contract.
- [CiAi observer #228](https://github.com/TrentBest/SimpleDemos/actions/runs/48223826016) passed.
- [Pages artifact build #35](https://github.com/TrentBest/SimpleDemos/actions/runs/48223826389) passed and uploaded artifact [16246953210](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16246953210) from the exact source above. Deployment was skipped.
- [Sith Policy #171](https://github.com/TrentBest/SimpleDemos/actions/runs/48223825891) failed closed because the four noncanonical branches remain; no branch was deleted.

The CSS-3D corridor and semantic terminal are now included in the validated artifact. Automated Chromium acceptance has passed for the scripted visitor journey; manual multi-browser/device and assistive-technology review remains outstanding. The artifact has not been deployed publicly.

## Semantic interaction and browser acceptance — 2026-12-09

- Compiled FSM_UserIO consumer: [workflow #48250249206](https://github.com/TrentBest/SimpleDemos/actions/runs/48250249206) passed all seven semantic checks and uploaded [proof artifact 16257554130](https://github.com/TrentBest/SimpleDemos/actions/runs/48245400825/artifacts/16256581228). The exact FSM_UserIO development dependency SHA recorded by the run is `a0ae8cb1ee34330d8e0c287b1099623f2f8b2596`.
- Gallery validation: [#48247212251](https://github.com/TrentBest/SimpleDemos/actions/runs/48247212251) passed for the eight-station source.
- Pages artifact build: [#48247067275](https://github.com/TrentBest/SimpleDemos/actions/runs/48247067275) passed and uploaded artifact [16256807188](https://github.com/TrentBest/SimpleDemos/actions/runs/48247067275/artifacts/16256807188); deployment was skipped.
- CiAi observer: [#48247212296](https://github.com/TrentBest/SimpleDemos/actions/runs/48247212296) passed.
- Browser acceptance: [Chromium visitor journey #48249221309](https://github.com/TrentBest/SimpleDemos/actions/runs/48249221309) passed touch Previous/Next, WASD/arrow navigation, keyboard Enter and pointer station inspection, semantic fixture traces, Delete rejection, reduced motion, Escape handling, mobile fallback, and zero page errors.
- Sith Policy: [#48247212312](https://github.com/TrentBest/SimpleDemos/actions/runs/48247212312) failed closed because the repository still has noncanonical branches. No branch was deleted.

The exact site revision for the Pages artifact is `6d55636575ab7a590d1c8aefb84959a77f2f6bef`. Automated browser coverage is not a substitute for manual multi-browser, device, keyboard-only, screen-reader, and visual review. No deployment, release, or merge is claimed.

## Concurrency station refresh and current Pages artifact — 2026-12-09

Station 06 is now titled **Independent FSM Groups Under Load**. Its card distinguishes the serial and concurrent paths, states the per-worker correctness gate, links to the current evidence, and retains the explicit warning that this experiment is not a thread-safety guarantee. The evidence guide and repository README report the same limits.

Exact site source: [`cb7c03cf`](https://github.com/TrentBest/SimpleDemos/commit/cb7c03cf4ffa2340a0cea94746fd23ef006cf8f5).
- [Pages artifact build #43 validation](https://github.com/TrentBest/SimpleDemos/actions/runs/48458905312) passed.
- [Pages artifact build #43](https://github.com/TrentBest/SimpleDemos/actions/runs/48458905312) passed and uploaded the `github-pages` artifact [16358924707](https://api.github.com/repos/TrentBest/SimpleDemos/actions/artifacts/16358924707).
- [Chromium visitor acceptance #6](https://github.com/TrentBest/SimpleDemos/actions/runs/48458904930) passed the eight-station index, reduced-motion behavior, walk navigation, semantic teaching trace, host-policy rejection, Escape exit, mobile fallback, and zero page errors.
- [Sith Policy #237](https://github.com/TrentBest/SimpleDemos/actions/runs/48458904712) failed closed because six branches remain. The [branch reconciliation ledger](BRANCH_RECONCILIATION.md) records their unique work and review gates; no branch was deleted.

The artifact is validated and uploaded, but the deployment job was skipped. This is not a public Pages deployment. Manual multi-browser/device and assistive-technology review remains outstanding.

## MultiThreadedStress controls, lifecycle, and evidence — 2026-12-09

The concurrency experiment now has independent controls for worker count, maximum parallelism, measured iterations, warm-up iterations, and trial count. `Parallel.For` receives an explicit `MaxDegreeOfParallelism` for parallel scenarios; this is an upper bound, not a promise of exact simultaneous threads. Each FSM processing group is removed in a `finally` block after its measured work stops, using the published FSM_API 1.0.13 `RemoveProcessingGroup` contract. Escaped task exceptions are written to the per-trial `ExecutionError` field and fail the correctness gate. Each CSV row also records build configuration, source ref/commit, max parallelism, warm-up/iteration counts, per-worker completion counts, and environment metadata.

Implementation source: [`4140a74f`](https://github.com/TrentBest/SimpleDemos/commit/4140a74f454d42017bfed09e4a48b182a5531334); exact benchmark source including its workflow parameters: [`f307ffb3`](https://github.com/TrentBest/SimpleDemos/commit/f307ffb3709624c51b92988252657c4d6ffd6e24).
- [SimpleDemos CI #106](https://github.com/TrentBest/SimpleDemos/actions/runs/48458669071) passed the full solution build and bounded correctness smoke.
- [MultiThreadedStress Benchmark #16](https://github.com/TrentBest/SimpleDemos/actions/runs/48458662816) passed all four worker/max-parallelism configurations (1/2/4/8), seven measured trials per scenario, and uploaded four raw CSV/log artifacts.

The observed serial/concurrent independent-group median times were 40.17/40.80 ms (1 worker), 16.93/16.46 ms (2), 18.51/19.15 ms (4), and 9.94/13.34 ms (8). The concurrent path was slightly faster only at two workers and slower at one, four, and eight. This is mixed scaling on one hosted runner, not a consistent speedup, general performance conclusion, or thread-safety claim. FSM_API internal error observability and repeated create/destroy stress remain open research slices.


## MultiThreadedStress lifecycle and diagnostic follow-up — 2026-12-10

The experiment's FSM update scenarios are both serialized on FSM_API's designated update-owner thread: one ticks all instances in a shared group; the other ticks independent groups in sequence. The `RepeatedCreateDestroy` scenario uses a fresh context for every cycle, performs a condition-driven `Active` → `Completed` transition, and verifies initial enter, active exit, target-state entry, and completed-state exit counts. Separate preflight probes inject an expected failure and cancel a non-FSM `Parallel.For`; both paths join/stop workers, remove the live FSM group, and verify context invalidation.

The runner subscribes to the public `FSM_API.Error.OnInternalApiError` event and records emitted messages/exceptions. Normal `newly registered` notices are informational, update-tick threshold notices are performance warnings, and unexpected API error messages fail the correctness gate. CSV columns expose lifecycle enter/exit counts, state-transition counts, cleanup-self-test status, diagnostic counts, and source/environment provenance. Failed scenarios retain their diagnostic evidence but do not contribute timing summaries; passing scenarios report minimum, median, and maximum elapsed time and throughput.

Implementation and benchmark workflow changes are on `development`. Exact-head SimpleDemos CI [#118](https://github.com/TrentBest/SimpleDemos/actions/runs/48486672813) passed; the five-scenario benchmark [#35](https://github.com/TrentBest/SimpleDemos/actions/runs/48486672804) passed all four worker-count jobs and seven trials, with 500 verified state transitions per lifecycle trial, passing failure/cancellation cleanup probes, zero API errors, and one recorded update-tick warning. Both FSM update scenarios honor the single-owner contract; only non-FSM controls run in parallel. The latest Gauntlet station source [89dccffd](https://github.com/TrentBest/SimpleDemos/commit/89dccffdffbc7e7bc77d0d7113fab6eef4281ba6) now reflects the single-owner contract and lifecycle/cleanup evidence. Gallery Validation [#191](https://github.com/TrentBest/SimpleDemos/actions/runs/48486996261), Pages artifact build [#48](https://github.com/TrentBest/SimpleDemos/actions/runs/48486996684) (artifact [16373202812](https://github.com/TrentBest/SimpleDemos/actions/runs/48486996684/artifacts/16373202812)), and Chromium visitor acceptance [#11](https://github.com/TrentBest/SimpleDemos/actions/runs/48486996410) all passed. Deployment remains skipped. No claim of thread safety, universal performance, public deployment, release, merge, or branch cleanup is made.


## Foxes & Dogs capture vignette — implementation update

A separate stateless `FoxCaptureVignette` now evaluates a fixed 10-second, six-beat slapstick presentation: forelimb reach into an obscuring dust cloud, deterministic bounded cloud shake, cartoon X-eye reveal, dog release, tombstone manifestation, and angel-fox ascent. It does not mutate the baseline habitat or establish physical capture. Focused tests cover beat order, deterministic sampling, occlusion/reveal, tombstone/angel milestones, time bounds, and baseline-state isolation. The implementation and contract are in [FoxesAndDogs](../FoxesAndDogs/README.md) and [CAPTURE_VIGNETTE.md](../FoxesAndDogs/CAPTURE_VIGNETTE.md).

The integration research now identifies concrete Workshop boundaries rather than a speculative "Renderer → Visualize" label. Gestures exposes `GestureDefinition`, `GestureKeyframe`, named `PoseTransform` values, `GestureEvaluator.Evaluate` / `EvaluatedPose`, and host-driven `GesturePlayback` / `GestureSequencePlayback` with pause, resume, and cancellation. Renderer exposes `RenderSceneSnapshot` → `RenderFrame`; Visualize's `RendererFrameAdapter.AdaptWithProvenance` maps that frame to a `VisualizerFrame` while preserving source revision. A generic consumer-side QuadrupedRigMap and QuadrupedGestureAdapter now map Gesture named channels to selected quadruped parts; mapping the actual fox/dog asset rigs and the actual host presentation remain unimplemented.

StoryBuilder #64 owns the opening cinematic and authored beat continuity. Gestures #47 owns the reusable quadruped motion contract. SimpleDemos #15 owns habitat behavior and the optional capture timeline. Physics/host owns physical contact and outcomes. Renderer/Visualize own manifestation. These are coordination requests and identified API paths, not evidence that those integrations or the cinematic are complete.

**Still not delivered:** native 3D habitat scene resources and host, quadruped rig mapping, evaluated Gesture pose integration, physical capture scenario, StoryBuilder-approved opening manifest, browser/mobile/reduced-motion acceptance, Pages artifact, and deployment. No Pages deployment is claimed.
