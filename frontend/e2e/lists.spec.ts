import { expect, test } from "@playwright/test";
import { newCompany, newUser, signInAs } from "./people";
import { create, signIn, unique, workIn } from "./session";

async function newFloor(page: import("@playwright/test").Page) {
  const organization = await create(page, "organizations", { code: unique("ORG"), nameAr: "شركة", nameEn: unique("Company") });
  const nameEn = unique("Plaza");
  const nameAr = `ساحة ${nameEn}`;
  const details = { nameAr, nameEn, governorate: "Giza", city: "Giza", addressAr: "شارع", addressEn: "Street" };
  const property = await create(page, "properties", { operatorOrganizationId: organization, code: unique("P"), details });
  const building = await create(page, `properties/${property}/buildings`, { code: "B1", nameAr: "مبنى", nameEn: "Building" });
  const floor = await create(page, `properties/${property}/buildings/${building}/floors`, { number: 1 });
  return { organization, property, floor, nameEn, nameAr };
}

test("units are searched, filtered and paged by the server, and the address remembers it", async ({ page }) => {
  await signIn(page);
  const { property, floor } = await newFloor(page);
  const prefix = unique("PG");
  const newUnit = (i: number) =>
    create(page, "units", { floorId: floor, code: `${prefix}-${i}`, details: { type: i === 0 ? "MeetingRoom" : "DayOffice", areaSqm: 20 } });
  for (let first = 0; first < 21; first += 7) await Promise.all(Array.from({ length: 7 }, (_, i) => newUnit(first + i)));

  await page.goto(`/units?property=${property}`);
  await expect(page.getByText("Page 1 of 2, 21 in total")).toBeVisible();
  await page.getByRole("button", { name: "Next" }).click();
  await expect(page.locator("tbody tr")).toHaveCount(1);
  await page.reload();
  await expect(page.getByText("Page 2 of 2, 21 in total")).toBeVisible();

  await page.getByLabel("Type").selectOption("MeetingRoom");
  await expect(page.getByText("Page 1 of 1, 1 in total")).toBeVisible();
  await page.getByLabel("Type").selectOption("");
  await page.getByLabel("Search", { exact: true }).fill(`${prefix}-20`);
  await expect(page.locator("tbody tr")).toHaveCount(1);
  await page.getByLabel("Search", { exact: true }).fill("no-such-unit");
  await expect(page.getByText("Nothing found")).toBeVisible();
});

test("a result opens even when it is clicked before the search has run", async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const user = await newUser(page, { places: { [company.id]: ["Management"] } });
  const theirs = await signInAs(browser, user.email);
  // The page of the person opens slowly, so the search would have time to run after the click.
  await theirs.route(new RegExp(`/users/${user.id}`), async (route) => {
    await new Promise((resolve) => setTimeout(resolve, 1000));
    await route.continue();
  });
  await theirs.goto("/users");
  const person = theirs.getByRole("main").getByRole("link", { name: user.fullName });
  await expect(person).toBeVisible();
  await theirs.getByLabel("Search", { exact: true }).fill(user.email);
  await person.click();
  await expect(theirs).toHaveURL(`/users/${user.id}`);
  await expect(theirs.getByRole("heading", { level: 1, name: user.fullName })).toBeVisible();
});

test("a stale edit and a refused delete are explained", async ({ page }) => {
  await signIn(page);
  const { property, nameEn } = await newFloor(page);
  await page.goto(`/properties/${property}/edit`);
  await page.getByLabel("City").fill("Dokki");

  const current = (await (await page.request.get(`/api/v1/properties/${property}`)).json()).data;
  const { nameAr, governorate, addressAr, addressEn, version } = current;
  const details = { nameAr, nameEn, governorate, city: "Haram", addressAr, addressEn };
  const saved = await page.request.put(`/api/v1/properties/${property}`, { data: { details, isActive: true, version }, headers: { origin: new URL(page.url()).origin } });
  expect(saved.status()).toBe(200);

  await page.getByRole("button", { name: "Save" }).click();
  await expect(page.locator("form [role=alert]")).toBeVisible();
  await expect(page.getByLabel("City")).toHaveValue("Dokki");

  await page.goto(`/properties/${property}`);
  await expect(page.getByText("Haram")).toBeVisible();
  await page.getByRole("button", { name: "Delete", exact: true }).click();
  await page.getByRole("dialog").getByRole("button", { name: "Delete", exact: true }).click();
  await expect(page.getByRole("dialog").getByRole("alert")).toBeVisible();
});

test("the portal works in Arabic, right to left, and switches language in place", async ({ page }) => {
  await signIn(page, "ar");
  const { property, nameAr, nameEn } = await newFloor(page);
  await page.goto(`/properties/${property}`);
  await expect(page.locator("html")).toHaveAttribute("dir", "rtl");
  await expect(page.getByRole("heading", { name: nameAr })).toBeVisible();
  const sidebar = (await page.locator(".sidebar").boundingBox())!;
  expect(sidebar.x).toBeGreaterThan(600);
  await page.getByRole("button", { name: "English" }).click();
  await expect(page.getByRole("heading", { name: nameEn, exact: true })).toBeVisible();
  await expect(page.locator("html")).toHaveAttribute("dir", "ltr");
});

test("no page scrolls sideways on a phone", async ({ page }) => {
  await page.setViewportSize({ width: 375, height: 800 });
  await signIn(page, "ar");
  const { organization, property, floor } = await newFloor(page);
  await workIn(page, organization, "ar");
  const unit = await create(page, "units", { floorId: floor, code: unique("M"), details: { type: "DayOffice", areaSqm: 20 } });
  const tenant = await create(page, "tenants", { servicingOrganizationId: organization, nameAr: "مستأجر", nameEn: unique("Tenant") });
  const me = (await (await page.request.get("/api/v1/auth/me")).json()).data.id;
  const role = (await (await page.request.get("/api/v1/roles")).json()).data.find((x: { name: string }) => x.name === "Finance").id;
  const people = ["/users", "/users/new", `/users/${me}`, `/users/${me}/edit`, "/roles", "/roles/new", `/roles/${role}/edit`, "/tenants", "/tenants/new", `/tenants/${tenant}`, `/tenants/${tenant}/edit`, "/account"];
  for (const path of [...people, "/", "/properties", "/units", "/owners", "/agreements", `/agreements?property=${property}`, "/organizations", `/properties/${property}`, `/units/${unit}`, `/units/${unit}/edit`, "/properties/new"]) {
    await page.goto(path);
    await expect(page.locator("h1")).toBeVisible();
    await expect(page.locator(".spinner")).toHaveCount(0);
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflow, path).toBeLessThanOrEqual(0);
  }
});

test("on a phone the menu and the filters open from their buttons", async ({ page }) => {
  await page.setViewportSize({ width: 375, height: 800 });
  await signIn(page);
  await expect(page.locator(".sidebar")).toBeHidden();
  await page.getByRole("button", { name: "More" }).click();
  await page.getByRole("dialog").getByRole("link", { name: "Units" }).click();
  await expect(page.getByRole("heading", { name: "Units" })).toBeVisible();
  await expect(page.getByRole("dialog")).toHaveCount(0);

  await expect(page.getByLabel("Type")).toBeHidden();
  await page.getByRole("button", { name: "Filters" }).click();
  await page.getByLabel("Type").selectOption("MeetingRoom");
  await expect(page).toHaveURL(/type=MeetingRoom/);

  await page.getByRole("button", { name: "More" }).click();
  await page.getByRole("dialog").getByRole("button", { name: "Sign out" }).click();
  await expect(page).toHaveURL(/sign-in/);
});
