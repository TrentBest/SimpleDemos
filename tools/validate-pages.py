#!/usr/bin/env python3
"""Validate the static SimpleDemos gallery and its generated Pages provenance."""

from __future__ import annotations

import json
import re
import sys
from html.parser import HTMLParser
from pathlib import Path


REQUIRED_TEXT = (
    "Build the experience.",
    "Inspect the evidence.",
    "Question",
    "Model",
    "Run / Observe",
    "Evidence",
    "Limits",
    "Owning repository",
    "This gallery includes a native Foxes & Dogs WebGPU preview",
    "Artifact provenance",
    "OWNER",
    "PROOF",
    "build.json",
    "simpledemos.pages-build.v1",
    "sourceSha",
    "sourceRef",
    "runId",
    "runAttempt",
    "runUrl",
    "THE<br>GAUNTLET",
    "Independent FSM Groups",
    "Semantic Interaction",
    "FSM_UserIO",
    "Signal translator · browser teaching model",
    "Awaiting a fixture signal",
    "EXECUTION",
    "Not a thread-safety guarantee",
    "ENTER WALK MODE",
    "PRESENTATION NAVIGATION",
    "left-click inspect",
    "station-inspection",
    "walk-prev",
    "walk-next",
    "Observe",
    "Trace",
    "Challenge",
    "Skip introduction",
    "Replay arrival",
    "prefers-reduced-motion",
    'aria-modal="true"',
)


EXPECTED_EVIDENCE_URLS = (
    "https://github.com/TrentBest/SimpleDemos/actions/runs/47982255918",
    "https://github.com/TrentBest/SimpleDemos/actions/runs/48222388410",
    "https://github.com/TrentBest/SimpleDemos/actions/runs/48222388281",
    "https://github.com/TrentBest/SimpleDemos/actions/runs/48222388757",
    "https://github.com/TrentBest/SimpleDemos/actions/runs/47967780606",
)


class GalleryParser(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.station_count = 0
        self.station_meta_count = 0
        self.links: list[str] = []
        self.title_open = False
        self.title_text: list[str] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        values = dict(attrs)
        if tag == "a":
            href = values.get("href")
            if href:
                self.links.append(href)
        if tag == "a" and "station" in (values.get("class") or "").split():
            self.station_count += 1
        if tag == "p" and "station-meta" in (values.get("class") or "").split():
            self.station_meta_count += 1
        if tag == "title":
            self.title_open = True

    def handle_endtag(self, tag: str) -> None:
        if tag == "title":
            self.title_open = False

    def handle_data(self, data: str) -> None:
        if self.title_open:
            self.title_text.append(data)


def validate_artifact_provenance(root: Path, failures: list[str]) -> None:
    record_path = root / "build.json"
    if not record_path.exists():
        return

    try:
        record = json.loads(record_path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as error:
        failures.append(f"generated build.json is not valid JSON: {error}")
        return

    required = (
        "schema",
        "repository",
        "sourceRef",
        "sourceSha",
        "workflow",
        "runId",
        "runAttempt",
        "runUrl",
    )
    missing = [key for key in required if not record.get(key)]
    if missing:
        failures.append(f"generated build.json is missing required fields: {', '.join(missing)}")
        return

    if record["schema"] != "simpledemos.pages-build.v1":
        failures.append("generated build.json has an unsupported schema")
    if not re.fullmatch(r"[0-9a-f]{40}", str(record["sourceSha"])):
        failures.append("generated build.json sourceSha must be a full 40-character Git SHA")
    if not re.fullmatch(r"[0-9]+", str(record["runId"])):
        failures.append("generated build.json runId must be numeric")
    if not isinstance(record["runAttempt"], int) or record["runAttempt"] < 1:
        failures.append("generated build.json runAttempt must be a positive integer")
    expected_url = (
        f"https://github.com/{record['repository']}/actions/runs/{record['runId']}"
    )
    if record["runUrl"] != expected_url:
        failures.append("generated build.json runUrl must identify its own repository and run")


def validate_native_artifacts(root: Path, failures: list[str]) -> None:
    native = root / "native-visualize"
    manifest_path = native / "frames.json"
    if not manifest_path.is_file():
        # Static gallery validation runs against the source tree before the Pages
        # workflow generates native frames. The assembled publication artifact is
        # named _site and must contain the complete generated proof.
        if root.name == "_site":
            failures.append("generated native habitat frames.json is missing from the Pages artifact")
        return

    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as error:
        failures.append(f"generated native habitat frames.json is not valid JSON: {error}")
        return

    if manifest.get("schema") != "simpledemos.foxes-and-dogs.visualize-proof.v1":
        failures.append("native habitat manifest has an unsupported schema")

    source = manifest.get("source") or {}
    renderer = manifest.get("renderer") or {}
    visualize = manifest.get("visualize") or {}
    expected_frames = [f"frame-{tick:04d}.browser-submission.json" for tick in range(0, 241, 4)]

    if source.get("finalTick") != 240:
        failures.append("native habitat must finish at authoritative domain tick 240")
    if source.get("frameStride") != 4:
        failures.append("native habitat frame stride must remain 4 ticks")
    if source.get("frameCount") != len(expected_frames):
        failures.append(f"native habitat must export exactly {len(expected_frames)} snapshots")
    if manifest.get("frames") != expected_frames:
        failures.append("native habitat frame manifest must enumerate every expected tick in order")
    if source.get("foxCount") != 2 or source.get("dogCount") != 2:
        failures.append("native habitat must contain two foxes and two dogs")
    foxes = source.get("foxes") or []
    if len(foxes) != 2:
        failures.append("native habitat must describe both fox roles")
    else:
        roles = {fox.get("role") for fox in foxes}
        if "independent-patrol-never-enters-dog-encounter-lane" not in roles:
            failures.append("one fox must have an independent patrol that avoids the dog encounter lane")
        if "approaches-jumps-over-dog-lands-and-departs" not in roles:
            failures.append("one fox must have a documented jump encounter")
    encounter = source.get("encounter") or {}
    if encounter.get("jumpApex", 0) < 1.5:
        failures.append("fox encounter jump apex must be visibly elevated")
    if renderer.get("finalCommandCount") != 69:
        failures.append("native habitat final Renderer frame must contain 69 detailed animal/ground part draws")
    if renderer.get("sourceRevision") != 240:
        failures.append("native habitat Renderer provenance must identify final domain tick 240")
    if visualize.get("diagnosticArtifact") != "foxes-and-dogs.svg":
        failures.append("native habitat diagnostic SVG provenance is missing")

    for filename in expected_frames:
        path = native / filename
        if not path.is_file() or path.stat().st_size == 0:
            failures.append(f"native habitat snapshot is missing or empty: {filename}")

    for filename in ("foxes-and-dogs.svg", "browser-submission.mjs", "browser-webgpu-backend.mjs"):
        path = native / filename
        if not path.is_file() or path.stat().st_size == 0:
            failures.append(f"native habitat runtime asset is missing or empty: {filename}")


def main() -> int:
    root = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("site")
    entry = root / "index.html"
    if not entry.is_file():
        print(f"FAIL: missing {entry}")
        return 1

    source = entry.read_text(encoding="utf-8")
    parser = GalleryParser()
    parser.feed(source)
    parser.close()

    failures: list[str] = []
    if not "".join(parser.title_text).strip():
        failures.append("document title is empty")
    if parser.station_count != 9:
        failures.append(f"expected exactly 9 stations, found {parser.station_count}")
    if parser.station_meta_count != 9:
        failures.append(f"every station must expose owner and proof metadata; found {parser.station_meta_count} metadata blocks")
    if not parser.links:
        failures.append("no navigation links found")
    for evidence_url in EXPECTED_EVIDENCE_URLS:
        if evidence_url not in parser.links:
            failures.append(f"verified evidence ledger link is missing or stale: {evidence_url}")
    for link in parser.links:
        if not link.startswith("https://") and link not in {"build.json", "./native-visualize/"}:
            failures.append(
                f"navigation target is not an explicit HTTPS URL or known local artifact asset: {link}"
            )

    for phrase in REQUIRED_TEXT:
        if phrase.casefold() not in source.casefold():
            failures.append(f"required visitor/evidence text is missing: {phrase}")

    if 'id="build-provenance"' not in source or 'fetch("build.json"' not in source:
        failures.append("artifact provenance must be surfaced from the generated build.json record")
    if 'id="artifact-run-link"' not in source:
        failures.append("artifact run link must resolve from the generated provenance record")
    if 'id="arrival-provenance"' not in source:
        failures.append("arrival must expose the artifact identity when available")
    for control in ('id="enter-gauntlet"', 'id="skip-arrival"', 'id="replay-arrival"'):
        if control not in source:
            failures.append(f"arrival experience control is missing: {control}")
    for stale in (
        "47466700308",
        "47466700177",
        "47466700057",
        "47700807340",
        "47700807143",
        "47700806950",
        "47700807023",
        "deployment workflow is intentionally not installed",
        "build.source_sha",
        "build.source_ref",
        "build.run_id",
        "build.run_attempt",
        "build.run_url",
        "Minesweeper: One Domain, Many Hosts",
        "06 / INTERACTION",
    ):
        if stale.casefold() in source.casefold():
            failures.append(f"stale evidence or contract reference remains in gallery: {stale}")

    native_host = root / "native-visualize" / "index.html"
    if not native_host.is_file():
        failures.append(f"missing native habitat WebGPU host: {native_host}")
    else:
        host_source = native_host.read_text(encoding="utf-8")
        for phrase in ("precomputed C# frames", "createVisualizerWebGpuBackend", "parseVisualizerBrowserSubmission"):
            if phrase.casefold() not in host_source.casefold():
                failures.append(f"native habitat host is missing required Visualize contract: {phrase}")

    validate_artifact_provenance(root, failures)
    validate_native_artifacts(root, failures)

    if failures:
        for failure in failures:
            print(f"FAIL: {failure}")
        return 1

    print(
        f"PASS: {entry} — {parser.station_count} stations, "
        f"{len(parser.links)} HTTPS links, provenance contract present"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
