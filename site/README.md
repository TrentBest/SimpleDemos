# SimpleDemos gallery prototype

Open `index.html` directly in a modern browser to preview the static demonstration-gallery front door. It has no build-time package dependencies and does not execute the domain demonstrations inside the page.

The gallery is an index into authoritative source, reproducible commands, Actions evidence, and explicitly stated limitations. The domain repositories remain the owners of implementation semantics and tests. The [experience brief](../docs/EXPERIENCE_BRIEF.md) records the visitor journey, station boundaries, evidence vocabulary, and StoryBuilder handoff.

## Validation

From the repository root:

```bash
python tools/validate-pages.py site
```

The validator checks the entry point, required visitor/evidence language, station count, explicit HTTPS destinations (with the single local `build.json` artifact link allowed), and the provenance-reader wiring. It also rejects known stale run identifiers and obsolete deployment claims.

## Publication boundary

This is site content only. The `SimpleDemos Pages` Actions workflow assembles and validates a provenance-stamped artifact on `development` pushes and pull requests. Deployment is a separate manual-dispatch action requiring `deploy=true` on `development`, and delegates the final deployment step to CiAi's reusable Pages workflow pinned to an immutable commit. Ordinary pushes and pull requests never deploy. The generated `build.json` record identifies the exact source ref/SHA and artifact-producing workflow run. When served from Pages, the gallery reads that record and displays the revision/run link; a local-file preview may fall back to the static explanation because browsers can restrict local fetches. This provenance proves the identity of the site artifact, not the correctness of every linked demonstration. The gallery must not be mistaken for a hosted WPF, live simulation, or production runtime.
