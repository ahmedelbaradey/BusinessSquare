import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import { create, signIn, unique, useLanguage } from "./session";

const standards = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"];

async function expectNoBarriers(page: Page, where: string) {
  await expect(page.locator("h1")).toBeVisible();
  await expect(page.locator(".spinner")).toHaveCount(0);
  const { violations } = await new AxeBuilder({ page }).withTags(standards).analyze();
  expect(violations.map((x) => ({ where, rule: x.id, at: x.nodes.map((n) => `${n.target} ${n.any[0]?.message ?? ""}`) }))).toEqual([]);
}

for (const language of ["en", "ar"] as const)
  for (const [screen, size] of [["desktop", { width: 1280, height: 800 }], ["phone", { width: 375, height: 800 }]] as const)
    test(`the pages meet WCAG 2.2 AA where a tool can tell: ${language}, ${screen}`, async ({ page }) => {
      test.slow(); // A dozen pages in one sign-in.
      await page.setViewportSize(size);
      await useLanguage(page.context(), language);
      await page.goto("/sign-in");
      await expectNoBarriers(page, "/sign-in");

      await signIn(page, language);
      const organization = await create(page, "organizations", { code: unique("ORG"), nameAr: "شركة", nameEn: unique("Company") });
      const details = { nameAr: "ساحة", nameEn: "Plaza", governorate: "Giza", city: "Giza", addressAr: "شارع", addressEn: "Street" };
      const property = await create(page, "properties", { operatorOrganizationId: organization, code: unique("P"), details });
      const building = await create(page, `properties/${property}/buildings`, { code: "B1", nameAr: "مبنى", nameEn: "Building" });
      const floor = await create(page, `properties/${property}/buildings/${building}/floors`, { number: 1 });
      const unit = await create(page, "units", { floorId: floor, code: unique("U"), details: { type: "DayOffice", areaSqm: 20 } });
      for (const path of ["/", "/units", `/units/${unit}`, "/units/new", `/properties/${property}`, "/agreements", `/agreements?property=${property}`, "/users", "/roles", "/roles/new", "/account"]) {
        await page.goto(path);
        await expectNoBarriers(page, path);
      }
    });
