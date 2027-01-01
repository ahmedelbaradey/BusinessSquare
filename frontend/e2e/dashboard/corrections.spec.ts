import { expect, test } from "@playwright/test";
import { newCompany, workIn } from "../support/people";
import { addFile, floorPlan, newProperty, newUnit, publishUnit } from "../support/portfolio";
import { create, read, signIn, unique } from "../support/session";

test("a company and an owner are corrected", async ({ page }) => {
  await signIn(page);
  const company = await newCompany(page);
  await workIn(page, company.id);
  const save = () => page.getByRole("button", { name: "Save" }).click();

  await page.goto(`/organizations?search=${company.name}`);
  await page.getByRole("link", { name: company.name }).click();
  const renamed = unique("Renamed");
  await page.getByLabel("Name in English").fill("");
  await save();
  await expect(page.getByText("This field is required.")).toBeVisible();
  await page.getByLabel("Name in English").fill(renamed);
  await page.getByLabel("Tax number").fill("123-456-789");
  await save();
  await expect(page).toHaveURL(/\/organizations$/);
  await page.getByLabel("Search", { exact: true }).fill(renamed);
  await expect(page.getByRole("row", { name: renamed })).toContainText("Active");

  const before = unique("Owner");
  await create(page, "owners", { organizationId: company.id, details: { type: "Individual", nameAr: "مالك", nameEn: before } });
  await page.goto(`/owners?search=${before}`);
  await page.getByRole("link", { name: before }).click();
  await page.getByLabel("Type").selectOption({ label: "Company" });
  await page.getByLabel("Email").fill("owner@nile.example");
  await page.getByLabel("Phone").fill("0223456789");
  await save();
  await expect(page).toHaveURL(/\/owners$/);
  await page.getByLabel("Search", { exact: true }).fill(before);
  const row = page.getByRole("row", { name: before });
  await expect(row).toContainText("Company");
  await expect(row).toContainText("owner@nile.example");
  await expect(row).toContainText("0223456789");
});

test("a building is renamed, and removed once it is empty", async ({ page }) => {
  await signIn(page);
  const { id } = await newProperty(page, (await newCompany(page)).id);
  await page.goto(`/properties/${id}`);
  const dialog = page.getByRole("dialog");
  await page.getByRole("button", { name: "Rename" }).click();
  await expect(dialog.getByLabel("Name in English")).toHaveValue("Main building");
  await dialog.getByLabel("Name in English").fill("North wing");
  await dialog.getByRole("button", { name: "Save" }).click();
  const building = page.getByRole("region", { name: "North wing" });
  await expect(building).toBeVisible();

  await building.getByRole("button", { name: "Edit floor" }).click();
  await dialog.getByLabel("Gross area").fill("0");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByText(/Enter a number from 0\.01/)).toBeVisible();
  await dialog.getByLabel("Gross area").fill("315.5");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(building.getByRole("cell", { name: "315.5" })).toBeVisible();

  const remove = async (what: string) => {
    await building.getByRole("button", { name: what }).click();
    await dialog.getByRole("button", { name: what }).click();
  };
  await remove("Delete building");
  await expect(dialog.getByRole("alert")).toBeVisible(); // It still has a floor.
  await dialog.getByRole("button", { name: "Cancel" }).click();
  await expect(dialog).toHaveCount(0);
  await remove("Delete floor");
  await expect(building.getByText("No floors yet")).toBeVisible();
  await remove("Delete building");
  await expect(page.getByText("No buildings yet")).toBeVisible();
  await page.getByRole("button", { name: "Delete", exact: true }).click();
  await dialog.getByRole("button", { name: "Delete", exact: true }).click();
  await expect(page).toHaveURL(/\/properties$/);
  expect((await page.request.get(`/api/v1/properties/${id}`)).status()).toBe(404);
});

test("a unit is edited, taken off the website and deleted", async ({ page }) => {
  await signIn(page);
  const { floor } = await newProperty(page, (await newCompany(page)).id);
  const unit = await publishUnit(page, floor, 75);
  await addFile(page, unit.id, "FloorPlan", floorPlan);
  await page.goto(`/units/${unit.id}`);
  await page.getByRole("main").getByRole("link", { name: "Edit" }).click();
  await expect(page.getByLabel("Area")).toHaveValue("75");
  await page.getByLabel("Area").fill("82.5");
  await page.getByLabel("Public name in English").fill("Corner office");
  await page.getByRole("button", { name: "Save" }).click();
  await expect(page.getByRole("heading", { name: `Unit ${unit.code}` })).toBeVisible();
  await expect(page.getByText("82.5")).toBeVisible();
  await expect(page.getByText("Corner office")).toBeVisible();

  const website = page.getByRole("group", { name: "Website" });
  await website.getByRole("button", { name: "Unpublish" }).click();
  await expect(website.getByText("Hidden", { exact: true })).toBeVisible();
  const dialog = page.getByRole("dialog");
  for (const file of ["plan.pdf", "room.png"]) {
    await page.getByRole("listitem").filter({ hasText: file }).getByRole("button", { name: "Delete" }).click();
    await expect(dialog).toContainText(`Delete ${file}?`);
    await dialog.getByRole("button", { name: "Delete" }).click();
    await expect(page.getByRole("link", { name: file })).toHaveCount(0);
  }
  await expect(page.getByText("No files yet")).toBeVisible();

  await page.getByRole("button", { name: "Delete", exact: true }).click();
  await dialog.getByRole("button", { name: "Delete", exact: true }).click();
  await expect(page).toHaveURL(/\/units$/);
  await page.goto(`/units/${unit.id}`);
  await expect(page.getByRole("main").getByRole("alert")).toBeVisible();
});

test("a file that is no picture is refused, and says so", async ({ page }) => {
  await signIn(page);
  const { floor } = await newProperty(page, (await newCompany(page)).id);
  await page.goto(`/units/${(await newUnit(page, floor)).id}`);
  const chooser = page.waitForEvent("filechooser");
  await page.getByRole("button", { name: "Add image" }).click();
  await (await chooser).setFiles({ name: "room.png", mimeType: "image/png", buffer: Buffer.from("<script>alert(1)</script>") });
  await expect(page.getByRole("main").getByRole("alert")).toBeVisible();
  await expect(page.getByText("No files yet")).toBeVisible();
});

test("an ownership and its agreement come to an end", async ({ page }) => {
  await signIn(page);
  const company = await newCompany(page);
  await workIn(page, company.id);
  const { id } = await newProperty(page, company.id);
  const ownerId = await create(page, "owners", { organizationId: company.id, details: { type: "Individual", nameAr: "مالك", nameEn: unique("Owner") } });
  await create(page, `properties/${id}/ownerships`, { ownerId, sharePercentage: 100, effectiveFrom: "2026-01-01", effectiveTo: null });
  await create(page, `properties/${id}/agreements`, { ownerId, type: "Lease", coverage: "Property", placeId: null, referenceNumber: "AG-7", startDate: "2026-02-01", endDate: null });
  await page.goto(`/agreements?property=${id}`);
  const dialog = page.getByRole("dialog");

  await page.getByRole("button", { name: "End ownership" }).click();
  await dialog.getByLabel("Last day of ownership").fill("2025-12-31"); // Before it began.
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByRole("alert").first()).toBeVisible();
  await dialog.getByLabel("Last day of ownership").fill("2026-06-30");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(page.getByRole("row", { name: /100%/ })).toContainText("30 Jun 2026");
  await expect(page.getByRole("button", { name: "End ownership" })).toHaveCount(0);

  await page.getByRole("button", { name: "Terminate" }).click();
  await dialog.getByRole("button", { name: "Terminate" }).click();
  await expect(page.getByRole("row", { name: /AG-7/ })).toContainText("Terminated");
  await expect(page.getByRole("row", { name: /AG-7/ }).getByRole("button")).toHaveCount(0);
  expect((await read(page, `properties/${id}/agreements`))[0].status).toBe("Terminated");
});
