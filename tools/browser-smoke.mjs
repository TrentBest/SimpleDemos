import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 1440, height: 960 } });
const pageErrors = [];
page.on("pageerror", error => pageErrors.push(error.message));

try {
  await page.goto("http://127.0.0.1:4173", { waitUntil: "networkidle" });
  assert.equal(await page.locator("a.station").count(), 8, "the static evidence index must contain eight stations");

  await page.emulateMedia({ reducedMotion: "reduce" });
  const orbitAnimation = await page.locator("#arrival").evaluate(element =>
    getComputedStyle(element, "::before").animationName);
  assert.equal(orbitAnimation, "none", "arrival orbit must respect reduced motion");

  await page.setViewportSize({ width: 390, height: 844 });
  await page.locator("#skip-arrival").click();
  await page.locator("#walk-toggle").click();
  await page.locator("#walk-next").click();
  assert.equal(await page.locator("a.station").nth(1).getAttribute("aria-current"), "true", "touch Next must advance one bay");
  await page.locator("#walk-prev").click();
  assert.equal(await page.locator("a.station").nth(0).getAttribute("aria-current"), "true", "touch Previous must return one bay");
  await page.keyboard.press("d");
  assert.equal(await page.locator("a.station").nth(1).getAttribute("aria-current"), "true", "WASD must advance one bay");
  await page.keyboard.press("a");
  assert.equal(await page.locator("a.station").nth(0).getAttribute("aria-current"), "true", "WASD must retreat one bay");
  for (let index = 0; index < 6; index += 1) {
    await page.keyboard.press("ArrowRight");
  }
  await page.keyboard.press("Enter");

  const dialog = page.locator("#station-inspection");
  await dialog.waitFor({ state: "visible" });
  assert.equal(await page.locator("#inspection-title").textContent(), "Semantic Interaction");
  assert.equal(await page.locator("#semantic-lab").isVisible(), true, "semantic station must expose its teaching model");

  const trace = page.locator("#semantic-trace");
  await page.locator('[data-semantic-signal="keyboard"]').click();
  const keyboardTrace = await trace.textContent();
  assert.match(keyboardTrace, /INTENT\s+confirm/);
  assert.match(keyboardTrace, /HOST POLICY\s+ACCEPTED/);
  assert.match(keyboardTrace, /EXECUTION\s+none/);

  await page.locator('[data-semantic-signal="pointer"]').click();
  const pointerTrace = await trace.textContent();
  assert.match(pointerTrace, /INTENT\s+confirm/);
  assert.match(pointerTrace, /HOST POLICY\s+ACCEPTED/);

  await page.locator('[data-semantic-signal="delete"]').click();
  const rejectedTrace = await trace.textContent();
  assert.match(rejectedTrace, /INTENT\s+delete/);
  assert.match(rejectedTrace, /HOST POLICY\s+REJECTED/);
  assert.match(rejectedTrace, /EXECUTION\s+none/);

  await page.keyboard.press("Escape");
  await page.locator("#station-inspection").waitFor({ state: "hidden" });
  assert.equal(await page.locator(".gallery").evaluate(element => element.classList.contains("walk-mode")), true);
  await page.locator("a.station").nth(6).click();
  await page.locator("#station-inspection").waitFor({ state: "visible" });
  await page.locator("#inspection-close").click();
  await page.keyboard.press("Escape");
  assert.equal(await page.locator(".gallery").evaluate(element => element.classList.contains("walk-mode")), false);

  assert.equal(await page.locator("a.station").count(), 8, "mobile layout must retain the complete static evidence index");
  assert.deepEqual(pageErrors, [], "browser runtime must not emit uncaught page errors");

  console.log("PASS: eight-station index, reduced motion, walk navigation, semantic teaching trace, policy rejection, Escape exits, mobile index, and zero page errors.");
} finally {
  await browser.close();
}
