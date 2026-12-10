# Minesweeper

A deterministic, host-independent Minesweeper game domain for the SimpleDemos playground.

## Architecture

- `MinesweeperGame` owns all rules and mutable game state.
- `CellId` is the stable row/column identity shared by every manifestation.
- `CellSnapshot` is the read model consumed by renderers and hosts.
- Seeded and fixed layouts make behavior reproducible in tests and demonstrations.
- UI code must call domain actions; it must never implement a second copy of reveal, flood-fill, flag, or terminal-state rules.

The domain is a project inside this repository, not a NuGet package. A browser, WPF, SVG, or 3D host can reference it directly.

## Current capabilities

- Deterministic seeded board generation and injectable fixed layouts
- First-reveal safety with deterministic mine relocation
- Neighbor mine counts
- Flag toggling and reveal protection
- Zero-cell flood reveal
- Win/loss terminal states
- Reset to the original mine layout
- Immutable cell snapshots
- Hidden mine placement during play, with the complete mine layout disclosed after a loss

## Run the tests

From the repository root:

```bash
dotnet test Minesweeper.Tests/Minesweeper.Tests.csproj
```

## Interactive manifestation status

A native Windows WPF host is proposed in [draft PR #12](https://github.com/TrentBest/SimpleDemos/pull/12). It routes left-click reveal, right-click flag, and new-board actions through this domain and consumes its snapshots; it does not duplicate game rules. The host is not yet part of the `development` branch, so the current working branch contains the domain and its tests, not the playable WPF application.

The next review should verify the complete terminal-board presentation (including all mines and incorrect flags), Windows-targeted build behavior, and the PR's CI evidence before that manifestation is accepted into `development`.
