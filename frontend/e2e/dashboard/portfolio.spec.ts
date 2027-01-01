import { expect, test } from "../support/test";
import { workIn } from "../support/people";
import { photo } from "../support/portfolio";
import { signIn, unique } from "../support/session";

/** One long journey on purpose: it is the order in which a new customer sets up their portfolio. */
test("from an empty system to an occupied, owned unit", async ({ page }) => {
  await signIn(page);
  const save = () => page.getByRole("button", { name: "Save" }).click();

  const company = unique("Company");
  await page.getByRole("link", { name: "Organizations" }).click();
  await page.getByRole("link", { name: "Add organization" }).click();
  await save();
  await expect(page.getByText("This field is required.").first()).toBeVisible();
  await page.getByLabel("Code").fill("bad code");
  await page.getByLabel("Name in Arabic").fill("شركة");
  await page.getByLabel("Name in English").fill(company);
  await save();
  await expect(page.getByText("Use letters, digits and hyphens only.")).toBeVisible();
  await page.getByLabel("Code").fill(unique("ORG"));
  await save();
  await page.getByLabel("Search").fill(company); // The list has more than one page when other tests add to it.
  await expect(page.getByRole("link", { name: company })).toBeVisible();
  const { items } = (await (await page.request.get(`/api/v1/organizations?search=${company}`)).json()).data;
  await workIn(page, items[0].id);

  const owner = unique("Owner");
  await page.getByRole("link", { name: "Owners" }).click();
  await page.getByRole("link", { name: "Add owner" }).click();
  await page.getByLabel("Registered with").selectOption({ label: company });
  await page.getByLabel("Name in Arabic").fill("مالك");
  await page.getByLabel("Name in English").fill(owner);
  await save();
  await page.getByLabel("Search").fill(owner);
  await expect(page.getByRole("link", { name: owner })).toBeVisible();

  const property = unique("Tower");
  await page.getByRole("link", { name: "Properties" }).click();
  await page.getByRole("link", { name: "Add property" }).click();
  await page.getByLabel("Operator").selectOption({ label: company });
  await page.getByLabel("Code").fill(unique("P"));
  await page.getByLabel("Name in Arabic").fill("برج");
  await page.getByLabel("Name in English").fill(property);
  await page.getByLabel("Governorate").fill("Cairo");
  await page.getByLabel("City").fill("New Cairo");
  await page.getByLabel("Address in Arabic").fill("شارع التسعين");
  await page.getByLabel("Address in English").fill("90th Street");
  await save();
  await expect(page.getByRole("heading", { name: property })).toBeVisible();

  const dialog = page.getByRole("dialog");
  const confirm = () => dialog.getByRole("button", { name: "Save" }).click();
  await page.getByRole("button", { name: "Add building" }).click();
  await dialog.getByLabel("Code").fill("B1");
  await dialog.getByLabel("Name in Arabic").fill("المبنى أ");
  await dialog.getByLabel("Name in English").fill("Block A");
  await confirm();
  const building = page.getByRole("region", { name: "Block A" });
  await building.getByRole("button", { name: "Add floor" }).click();
  await dialog.getByLabel("Floor number").fill("3");
  await dialog.getByLabel("Gross area").fill("420.5");
  await confirm();
  await expect(building.getByRole("cell", { name: "420.5" })).toBeVisible();

  await page.getByRole("button", { name: "Assign owner" }).click();
  await dialog.getByLabel("Owner").selectOption({ label: owner });
  await dialog.getByLabel("Share").fill("60");
  await dialog.getByLabel("From").fill("2026-01-01");
  await confirm();
  await expect(page.getByRole("cell", { name: "60%" })).toBeVisible();
  await page.getByRole("button", { name: "Draft agreement" }).click();
  await dialog.getByLabel("Owner").selectOption({ label: owner });
  await dialog.getByLabel("Type").selectOption({ label: "Lease from owner" });
  await dialog.getByLabel("Reference number").fill("AG-1");
  await dialog.getByLabel("Start date").fill("2026-02-01");
  await confirm();
  await page.getByRole("button", { name: "Activate" }).click();
  await dialog.getByRole("button", { name: "Activate" }).click();
  await expect(page.getByRole("row", { name: /AG-1/ }).getByText("Active", { exact: true })).toBeVisible();

  await building.getByRole("link", { name: "Add unit" }).click();
  const unit = unique("U");
  await page.getByLabel("Code").fill(unit);
  await page.getByLabel("Area").fill("75");
  await page.getByLabel("Capacity").fill("8");
  await save();
  await expect(page.getByRole("heading", { name: `Unit ${unit}` })).toBeVisible();
  await expect(page.getByText("Block A")).toBeVisible();

  // Rules come from the server and are shown as it worded them.
  const set = (status: string) => page.getByRole("button", { name: `Set to ${status}` }).click();
  await set("Reserved");
  await expect(page.locator(".card [role=alert]")).toBeVisible();
  await set("Ready");
  await expect(page.getByRole("group", { name: "Physical" }).getByText("Ready", { exact: true })).toBeVisible();
  await page.getByRole("button", { name: "Block", exact: true }).click();
  await dialog.getByLabel("Reason").fill("Painting");
  await dialog.getByLabel("End date").fill("2020-01-01");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByRole("alert")).toContainText("today or later");
  await dialog.getByLabel("End date").fill("2099-12-31");
  await confirm();
  const availability = page.getByRole("group", { name: "Availability" });
  await expect(availability.getByText(/Painting \(until .*2099\)/)).toBeVisible();
  await set("Open");
  await expect(availability.getByText("Painting")).toBeHidden();
  const publish = page.getByRole("button", { name: "Publish", exact: true });
  await expect(publish).toBeDisabled();
  await expect(page.getByText("Choose a delivery level first.")).toBeVisible();
  await page.getByRole("link", { name: "Edit" }).click();
  await page.getByLabel("Core & Shell").check();
  await page.getByLabel("Furnished").check();
  await save();
  await expect(page.getByText("Core & Shell, Furnished")).toBeVisible();
  await expect(page.getByText("Add an image first.")).toBeVisible();

  const chooser = page.waitForEvent("filechooser");
  await page.getByRole("button", { name: "Add image" }).click();
  await (await chooser).setFiles(photo);
  const image = page.getByRole("img", { name: "room.png" });
  await expect(image).toBeVisible();
  expect(await image.evaluate((x: HTMLImageElement) => x.decode().then(() => x.naturalWidth))).toBe(1);

  await publish.click();
  await expect(page.getByText("Published", { exact: true })).toBeVisible();
  for (const status of ["Reserved", "Signed, before handover", "Occupied"]) await set(status);
  await expect(page.getByRole("group", { name: "Commercial" }).getByText("Occupied", { exact: true })).toBeVisible();
  await expect(page.getByText("Hidden", { exact: true })).toBeVisible();

  await page.getByRole("link", { name: "Dashboard" }).click();
  await expect(page.getByTestId("occupancy-rate")).toBeVisible();
  await expect(page.getByText(/of .* m² is occupied/)).toBeVisible();
  await expect(page.getByText(/of .* units are occupied/)).toBeVisible();
  const actual = (await (await page.request.get("/api/v1/dashboard/summary")).json()).data;
  expect(actual.occupiedUnits).toBeGreaterThanOrEqual(1);
  // Other tests add records meanwhile, so compare what only this test changes.
  await expect(page.locator(".stat", { hasText: "Occupied units" }).locator("dd")).toHaveText(String(actual.occupiedUnits));
});
