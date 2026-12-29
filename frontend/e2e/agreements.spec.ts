import { expect, test, type Browser, type Page } from "@playwright/test";
import { create, signIn, unique, useLanguage } from "./session";
import { stack } from "./stack";

const password = "First-Passw0rd";

/** Someone with one role in one company, on a device of their own. */
async function hire(browser: Browser, admin: Page, role: string, organizationId: string) {
  const email = `${unique(role).toLowerCase()}@e2e.local`;
  await create(admin, "users", { fullName: unique(role), email, preferredLanguage: "en", password, roles: [], organizationRoles: [{ organizationId, roles: [role] }] });
  const context = await browser.newContext({ baseURL: stack.portalUrl });
  await useLanguage(context, "en");
  const page = await context.newPage();
  await signIn(page, "en", { email, password });
  return page;
}

test("Finance drafts an agreement for one floor, and Management approves it", async ({ page, browser }) => {
  await signIn(page);
  const organization = await create(page, "organizations", { code: unique("ORG"), nameAr: "شركة", nameEn: unique("Company") });
  const tower = unique("Tower");
  const details = { nameAr: "برج", nameEn: tower, governorate: "Cairo", city: "Cairo", addressAr: "شارع", addressEn: "Street" };
  const property = await create(page, "properties", { operatorOrganizationId: organization, code: unique("P"), details });
  const building = await create(page, `properties/${property}/buildings`, { code: "B1", nameAr: "مبنى", nameEn: "Block A" });
  for (const number of [1, 2]) await create(page, `properties/${property}/buildings/${building}/floors`, { number });

  const finance = await hire(browser, page, "Finance", organization);
  const landlord = unique("Landlord");
  await create(finance, "owners", { organizationId: organization, details: { type: "Individual", nameAr: "مالك", nameEn: landlord } });
  await finance.getByRole("link", { name: "Agreements" }).click();
  await finance.getByLabel("Property").selectOption({ label: tower });
  await finance.getByRole("button", { name: "Draft agreement" }).click();
  const dialog = finance.getByRole("dialog");
  await dialog.getByLabel("Owner").selectOption({ label: landlord });
  await dialog.getByLabel("Type").selectOption({ label: "Fill, leasing only" });
  await dialog.getByLabel("Covers").selectOption({ label: "One floor" });
  await dialog.getByLabel("Reference number").fill("FILL-1");
  await dialog.getByLabel("Start date").fill("2026-02-01");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByRole("alert").first()).toBeVisible(); // Which floor?
  await expect(dialog.getByLabel("Which one").getByRole("option")).toHaveText(["Choose…", "Block A, floor 1", "Block A, floor 2"]);
  await dialog.getByLabel("Which one").selectOption({ label: "Block A, floor 2" });
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog).toHaveCount(0);
  const drafted = finance.getByRole("row", { name: /FILL-1/ });
  await expect(drafted).toContainText("Block A, floor 2");
  await expect(drafted.getByRole("button")).toHaveCount(0);

  const management = await hire(browser, page, "Management", organization);
  await management.goto("/agreements?status=Draft");
  await expect(management.getByRole("row", { name: /FILL-1/ })).toContainText(tower);
  await management.getByRole("link", { name: "FILL-1" }).click();
  await expect(management.getByRole("button", { name: "Draft agreement" })).toHaveCount(0);
  await management.getByRole("button", { name: "Activate" }).click();
  await management.getByRole("dialog").getByRole("button", { name: "Activate" }).click();
  await expect(management.getByRole("row", { name: /FILL-1/ })).toContainText("Active");

  await finance.goto(`/agreements?property=${organization}`);
  await expect(finance.getByText("Property not found")).toBeVisible();
});
