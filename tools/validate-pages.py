#!/usr/bin/env python3
"""Validate the static SimpleDemos gallery entry point without network access."""

from __future__ import annotations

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
    "This is a static gallery experience",
    "Artifact provenance",
    "build.json",
    "simpledemos.pages-build.v1",
    "source_sha",
    "run_url",
    "THE<br>GAUNTLET",
    "Observe",
    "Trace",
    "Challenge",
    "Skip introduction",
    "Replay arrival",
    "prefers-reduced-motion",
    'aria-modal="true"',
)


class GalleryParser(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.station_count = 0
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
        if tag == "title":
            self.title_open = True

    def handle_endtag(self, tag: str) -> None:
        if tag == "title":
            self.title_open = False

    def handle_data(self, data: str) -> None:
        if self.title_open:
            self.title_text.append(data)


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
    if parser.station_count < 8:
        failures.append(f"expected at least 8 stations, found {parser.station_count}")
    if not parser.links:
        failures.append("no navigation links found")
    for link in parser.links:
        if not link.startswith("https://") and link != "build.json":
            failures.append(f"navigation target is not an explicit HTTPS URL or known local artifact asset: {link}")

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
    for stale in ("47466700308", "47466700177", "47466700057", "deployment workflow is intentionally not installed"):
        if stale.casefold() in source.casefold():
            failures.append(f"stale evidence or deployment claim remains in gallery: {stale}")

    if failures:
        for failure in failures:
            print(f"FAIL: {failure}")
        return 1

    print(
        f"PASS: {entry} — {parser.station_count} stations, "
        f"{len(parser.links)} HTTPS links, title and evidence language present"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
