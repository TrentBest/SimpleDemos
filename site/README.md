# SimpleDemos gallery prototype

Open `index.html` directly in a modern browser to preview the demonstration-gallery front door. It has no build-time package dependencies and does not execute the domain demonstrations inside the page.

The gallery is an index into authoritative source, reproducible commands, Actions evidence, and explicitly stated limitations. The domain repositories remain the owners of implementation semantics and tests. The [experience brief](../docs/EXPERIENCE_BRIEF.md) records the visitor journey, station boundaries, evidence vocabulary, and StoryBuilder handoff.

## Validation

From the repository root:

```bash
python tools/validate-pages.py site
```

The validator checks the entry point, required visitor/evidence language, station count, explicit HTTPS destinations (with the single local `build.json` artifact link allowed), and the provenance-reader wiring. It also rejects known stale run identifiers and obsolete deployment claims.

## Publication boundary

The `SimpleDemos Pages` Actions workflow assembles and validates a provenance-stamped artifact on `development` pushes and pull requests. A validated push to `development` is automatically published through the pinned CiAi reusable Pages workflow; pull requests never publish. Manual dispatch remains available for an explicit redeploy and still requires `deploy=true` on `development`. Changes to the Foxes & Dogs domain, its tests, the gallery, or the Pages workflow also trigger the development publication pipeline. The generated `build.json` record identifies the exact source ref/SHA and artifact-producing workflow run. When served from Pages, the gallery reads that record and displays the revision/run link; a local-file preview may fall back to the static explanation because browsers can restrict local fetches.

This gallery remains a static demonstration index, not a hosted runtime for WPF applications or live simulation servers. In particular, the Foxes & Dogs domain currently has deterministic C# patrol and gesture contracts, but no native Renderer → Visualize habitat host yet. A successful gallery deployment is not evidence that the living habitat is complete.
