import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 1440, height: 960 } });
const pageErrors = [];
page.on("pageerror", error => pageErrors.push(error.message));

try {
  await page.goto("http://127.0.0.1:4174/native-visualize/", { waitUntil: "networkidle" });

  const status = page.locator("#status");
  await status.waitFor();
  await page.waitForFunction(() => document.querySelector("#timeline").max === "60");
  assert.match(await status.textContent(), /Validated 61 native C# snapshots/);

  const manifestResponse = await page.request.get("http://127.0.0.1:4174/native-visualize/frames.json");
  assert.equal(manifestResponse.ok(), true, "the generated native habitat manifest must be published");
  const manifest = await manifestResponse.json();
  assert.equal(manifest.schema, "simpledemos.foxes-and-dogs.visualize-proof.v1");
  assert.equal(manifest.source.frameCount, 61);
  assert.equal(manifest.source.foxCount, 2);
  assert.equal(manifest.source.dogCount, 2);
  assert.deepEqual(
    manifest.source.foxes.map(fox => fox.role).sort(),
    ["approaches-jumps-over-dog-lands-and-departs", "independent-patrol-never-enters-dog-encounter-lane"].sort(),
    "the published scene must retain the independent patrol and separate jump encounter"
  );
  assert.ok(manifest.source.dogs.every(dog => dog.behavior === "stationary-sleeping"), "both published dogs must remain stationary and asleep");
  const motion = manifest.source.motionSamples;
  assert.equal(motion.length, 61, "every published native snapshot must carry its authoritative motion sample");
  assert.ok(motion.every(sample =>
    sample.patrolFox.x >= -4 && sample.patrolFox.x <= 4 &&
    sample.patrolFox.y === 0 && sample.patrolFox.z === -3.1
  ), "the independent fox must remain inside its bounded X-axis patrol lane");
  const sampleAt = tick => motion.find(sample => sample.tick === tick);
  assert.ok(sampleAt(100), "the patrol must publish its far-endpoint sample");
  assert.ok(Math.abs(sampleAt(100).patrolFox.x - 4) < 0.0001);
  assert.equal(sampleAt(100).patrolFox.direction, "Negative", "the fox must reverse at the far endpoint");
  assert.ok(Math.abs(sampleAt(104).patrolFox.x - 3.68) < 0.0001, "the return leg must retrace the same axis");
  assert.ok(Math.abs(sampleAt(200).patrolFox.x + 4) < 0.0001);
  assert.equal(sampleAt(200).patrolFox.direction, "Positive", "the fox must reverse at the near endpoint");
  assert.ok(Math.abs(sampleAt(204).patrolFox.x + 3.68) < 0.0001, "the second outbound leg must retrace the same axis");
  assert.ok(motion.some(sample => sample.encounterFox.beat === "Jump" && sample.encounterFox.height >= 1.64),
    "the published encounter trajectory must contain its visible jump apex");
  assert.equal(manifest.renderer.finalCommandCount, 69, "the final native Renderer frame must contain all animal and habitat draw commands");

  const svgResponse = await page.request.get("http://127.0.0.1:4174/native-visualize/foxes-and-dogs.svg");
  assert.equal(svgResponse.ok(), true, "the native Visualize diagnostic SVG must be included in the published artifact");
  const svg = await svgResponse.text();
  assert.match(svg, /<svg\b/, "the diagnostic artifact must be an SVG document");
  assert.ok(svg.length > 5000, "the generated native habitat SVG must contain substantive rendered geometry");
  assert.equal(await page.locator("#enter").isEnabled(), true);
  assert.equal(await page.locator("#timeline").isEnabled(), true);

  const canvas = page.locator("#surface");
  await canvas.focus();
  await page.keyboard.press("ArrowRight");
  assert.equal(await page.locator("#timeline").inputValue(), "1", "keyboard Right must advance one recorded frame");
  assert.equal(await page.locator("#frame-label").textContent(), "Frame 1 / 60");
  await page.keyboard.press("ArrowLeft");
  assert.equal(await page.locator("#timeline").inputValue(), "0", "keyboard Left must retreat one recorded frame");

  await page.locator("#timeline").evaluate(element => { element.value = "12"; element.dispatchEvent(new Event("input", { bubbles: true })); });
  assert.equal(await page.locator("#frame-label").textContent(), "Frame 12 / 60", "the touch-friendly timeline must expose its selected frame before WebGPU initialization");

  await page.emulateMedia({ reducedMotion: "reduce" });
  await page.waitForFunction(() => window.matchMedia("(prefers-reduced-motion: reduce)").matches && document.querySelector("#play").textContent === "Step frame");
  assert.equal(await page.locator("#play").textContent(), "Step frame", "reduced motion must replace continuous playback with deliberate single-frame stepping");
  await canvas.focus();
  await page.keyboard.press("ArrowRight");
  assert.equal(await page.locator("#timeline").inputValue(), "13");
  await page.waitForTimeout(350);
  assert.equal(await page.locator("#timeline").inputValue(), "13", "reduced motion must not start an animation loop");

  await page.setViewportSize({ width: 390, height: 844 });
  const canvasBox = await canvas.boundingBox();
  assert.ok(canvasBox && canvasBox.width <= 390, "habitat canvas must fit a narrow mobile viewport");
  assert.ok(await page.locator("#enter").isVisible());
  assert.ok(await page.locator("#timeline").isVisible());
  assert.deepEqual(pageErrors, [], "native habitat page must not emit uncaught browser errors");

  console.log("PASS: 61 generated C# snapshots load; keyboard and timeline frame selection work; reduced motion prevents continuous playback; mobile controls fit; zero uncaught page errors.");
} finally {
  await browser.close();
}
