# SimpleDemos branch reconciliation checkpoint

**Snapshot:** 2026-12-09 (repository state observed during the current review)  
**Canonical working branch:** `development`  
**Published branch:** `master`  
**Policy target:** exactly `development` + `master`

This is a preservation and review ledger, not a cleanup operation. The repository currently has six branches. No branch has been deleted, rewritten, merged, or force-updated as part of this review. Ahead/behind distances are measured against the `development` comparison-base SHA shown in the first row; later documentation and evidence commits may advance `development` without changing the reviewed branch inventory.

## Branch inventory

| Branch | Head at snapshot | Relationship to `development` | Existing work / review state | Disposition |
|---|---|---:|---|---|
| `development` | `a451bb79cff0ccd4873f66c1a3497eb6744fef8f` | Working head | Current implementation, tests, docs, Gauntlet, and evidence workflows. | Keep as the sole active work branch. |
| `master` | `6188af6ac47115cb81c14e07cad01fa4c384d6be` | `development` is 281 commits ahead; `master` is 68 commits ahead. | Published history. Diagnostic [PR #11](https://github.com/TrentBest/SimpleDemos/pull/11) proposes reconciling `master` into `development`; it is draft and currently not mergeable. | Preserve. Review the complete diff and conflicts before any reconciliation. Do not merge PR #11 blindly. |
| `FSM_COS` | `d02e23eaca3ad34cb700cf3023f093b6b2b496c1` | 1 unique commit ahead; 303 commits behind. | Adds a legacy `FSM-COS/` project and `FSM_COS.Tests/` files not present on `development`. No open PR was found for this branch. | Owner review required. Inspect and preserve any useful unique work before manual retirement. |
| `FSM_NN` | `73ebb393e9d15bbc38d824492acb3d6cd89f81f6` | 1 unique commit ahead; 303 commits behind. | Adds an `FSM_NN/` project and a solution entry not present on `development`. No open PR was found for this branch. | Owner review required. Inspect and preserve any useful unique work before manual retirement. |
| `feature/ontology-paces` | `7356fe07cd3036e859df599ef2a76e58212e6128` | 46 commits ahead; 266 commits behind. | Draft [PR #2](https://github.com/TrentBest/SimpleDemos/pull/2), currently not mergeable. Its unique contribution is the `OntologyPaces` sample, compiled materializer probe, manifest/config fixtures, workflow, and documentation. The sample is not part of `development`. | Do not merge wholesale. Decide whether the old proposal still has a current owner/use case; if retained, port only reviewed value onto current `development`. |
| `work/minesweeper-playable-wpf` | `09a82c3fb1881df917c57144dde9604c0db2076e` | 19 commits ahead; 123 commits behind. | Draft [PR #12](https://github.com/TrentBest/SimpleDemos/pull/12), currently mergeable, adds a native WPF host and related tests/docs/CI. Minesweeper feature work in SimpleDemos is paused for ownership review in [GitHackforFun #5](https://github.com/TrentBest/GitHackforFun/issues/5). GitHackforFun's review recommends keeping its existing `GitHackforFun.Core` as the authoritative game domain rather than transferring or maintaining a second game engine. | Keep the proposal isolated pending the owner's ownership decision. Do not merge, transfer, or delete it as part of SimpleDemos work. |

## Open pull-request gates

| PR | Direction | State | Why it is not an automatic merge |
|---|---|---|---|
| [#11 — Reconcile published master history into development](https://github.com/TrentBest/SimpleDemos/pull/11) | `master` → `development` | Draft; not mergeable | Diverged history and conflicts require complete diff review and an explicit preservation decision. |
| [#2 — Add OntologyPaces semantic bundle-resolution demo](https://github.com/TrentBest/SimpleDemos/pull/2) | `feature/ontology-paces` → `development` | Draft; not mergeable | 46-commit proposal is 262 commits behind current development; its end-to-end limits and upstream contracts must be reassessed. |
| [#12 — Add playable WPF Minesweeper demonstration](https://github.com/TrentBest/SimpleDemos/pull/12) | `work/minesweeper-playable-wpf` → `development` | Draft; mergeable | Technical mergeability does not resolve the cross-repository ownership decision. GitHackforFun #5 currently recommends a single authoritative GitHackforFun game domain. |

## Working rules

1. Continue implementation and documentation work directly on `development`.
2. Treat `master` as published history, not the working integration target.
3. Preserve unique branch work until it has been inspected and the owner chooses its disposition.
4. Do not infer that a green workflow makes a branch safe to merge or delete.
5. Do not treat GitHub's `mergeable` flag as an ownership or architectural approval.
6. Recompute this inventory before any later branch-retirement decision; commit distances are a snapshot and will change as `development` advances.

**Current result:** the repository remains outside the exact-two-branch policy (six branches observed). This review identifies the blockers and their unique work; it does not perform branch cleanup.

## Recheck — 2026-12-12

A fresh GitHub branch inventory still returns exactly these six names: `FSM_COS`, `FSM_NN`, `development`, `feature/ontology-paces`, `master`, and `work/minesweeper-playable-wpf`. The exact-two-branch policy therefore remains blocked. This recheck confirms the branch set; the detailed head SHAs and ahead/behind distances above remain the 2026-12-09 comparison snapshot and must be recomputed before any disposition decision.

The current open draft PR inventory remains:
- [#11 — published-master reconciliation](https://github.com/TrentBest/SimpleDemos/pull/11): not mergeable; retain for explicit history/conflict review.
- [#2 — OntologyPaces](https://github.com/TrentBest/SimpleDemos/pull/2): not mergeable; isolated proposal with no authorization for wholesale port or merge.
- [#12 — WPF Minesweeper](https://github.com/TrentBest/SimpleDemos/pull/12): GitHub reports mergeable, but the cross-repository ownership pause still blocks merge; GitHackforFun Core remains the authoritative domain pending owner decision.

The two legacy branches `FSM_COS` and `FSM_NN` have no open PR in the current inventory. Preserve their unique work for owner review. No branches were deleted, force-updated, merged, or otherwise changed by this recheck.


## Recheck — 2026-12-13

A fresh GitHub branch listing still returns exactly six branches: `FSM_COS`, `FSM_NN`, `development`, `feature/ontology-paces`, `master`, and `work/minesweeper-playable-wpf`. The current `development` head at this recheck is [`af8b01d57b1f37343149a6f3b3f114eb90af24fb`](https://github.com/TrentBest/SimpleDemos/commit/af8b01d57b1f37343149a6f3b3f114eb90af24fb). Sith Policy [#304](https://github.com/TrentBest/SimpleDemos/actions/runs/49073061950) therefore correctly remains fail-closed. The 2026-12-09 detailed branch-head and ahead/behind comparison remains a historical snapshot; recompute it before any branch disposition.

The source/Pages evidence checkpoint is separate from branch policy: exact-head simulation CI [#135](https://github.com/TrentBest/SimpleDemos/actions/runs/49072812679) passed on the preceding code-and-documentation revision; the current Gauntlet source [`af8b01d`](https://github.com/TrentBest/SimpleDemos/commit/af8b01d57b1f37343149a6f3b3f114eb90af24fb) passed Pages artifact build [#49](https://github.com/TrentBest/SimpleDemos/actions/runs/49073062274), Chromium visitor acceptance [#12](https://github.com/TrentBest/SimpleDemos/actions/runs/49073061999), Gallery Validation [#216](https://github.com/TrentBest/SimpleDemos/actions/runs/49073062004), and read-only CiAi observation [#355](https://github.com/TrentBest/SimpleDemos/actions/runs/49073061926). Deployment remains owner-authorized and was not initiated. No branch was deleted, rewritten, merged, or force-updated; open PR decisions remain unchanged.
