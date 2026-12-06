# SimpleDemos gallery prototype

Open `index.html` directly in a modern browser to preview the static demonstration-gallery front door. It has no build-time package dependencies and does not execute the domain demonstrations inside the page.

The gallery is an index into authoritative source, reproducible commands, Actions evidence, and explicitly stated limitations. The domain repositories remain the owners of implementation semantics and tests.

## Validation

From the repository root:

```bash
python tools/validate-pages.py site
```

The validator checks the entry point, required visitor/evidence language, station count, and that every current navigation target is an explicit HTTPS link.

## Publication boundary

This is site content only. The `SimpleDemos Pages` Actions workflow assembles and validates a provenance-stamped artifact on `development` pushes and pull requests. Deployment is a separate manual-dispatch action requiring `deploy=true` on `development`, and delegates the final deployment step to CiAi's reusable Pages workflow pinned to an immutable commit. Ordinary pushes and pull requests never deploy. The gallery must not be mistaken for a hosted WPF, live simulation, or production runtime.
