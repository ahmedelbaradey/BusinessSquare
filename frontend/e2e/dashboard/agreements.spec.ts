import { expect, test } from "@playwright/test";
import { newCompany, newUser } from "../support/people";
import { create, signIn, signInAs, unique } from "../support/session";

test("Finance drafts an agreement for one floor, and Management approves it", async ({ page, browser }) => {
  await signIn(page);
  const organization = (await newCompany(page)).id;
  const hire = async (role: string) => signInAs(browser, (await newUser(page, { places: { [organization]: [role] } })).email);
  const tower = unique("Tower");
  const details = { nameAr: "برج", nameEn: tower, governorate: "Cairo", city: "Cairo", addressAr: "شارع", addressEn: "Street" };
  const property = await create(page, "properties", { operatorOrganizationId: organization, code: unique("P"), details });
  const building = await create(page, `properties/${property}/buildings`, { code: "B1", nameAr: "مبنى", nameEn: "Block A" });
  for (const number of [1, 2]) await create(page, `properties/${property}/buildings/${building}/floors`, { number });

  const finance = await hire("Finance");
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

  const management = await hire("Management");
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
