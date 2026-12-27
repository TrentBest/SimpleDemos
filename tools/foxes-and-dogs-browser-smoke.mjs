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
