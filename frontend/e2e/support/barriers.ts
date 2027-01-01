import AxeBuilder from "@axe-core/playwright";
import { expect, type Page } from "@playwright/test";

const standards = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"];

/** WCAG 2.2 AA, as far as a tool can tell. */
export async function expectNoBarriers(page: Page, where: string) {
  await expect(page.locator("h1")).toBeVisible();
  await expect(page.locator(".spinner")).toHaveCount(0);
  const { violations } = await new AxeBuilder({ page }).withTags(standards).analyze();
  expect(violations.map((x) => ({ where, rule: x.id, at: x.nodes.map((n) => `${n.target} ${n.any[0]?.message ?? ""}`) }))).toEqual([]);
}

/** Nobody should have to scroll sideways. */
export async function expectToFit(page: Page, where: string) {
  const excess = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
  expect(excess, `${where} is wider than the screen`).toBeLessThanOrEqual(0);
}
