import { expect, test } from "@playwright/test";
import { newCompany, newUser } from "../support/people";
import { newProperty, newUnit } from "../support/portfolio";
import { read, signIn, signInAs, unique } from "../support/session";

test("units are searched, filtered and paged by the server, and the address remembers it", async ({ page }) => {
  await signIn(page);
  const property = await newProperty(page, (await newCompany(page)).id);
  const prefix = unique("PG");
  const addUnit = (i: number) => newUnit(page, property.floor, { code: `${prefix}-${i}`, type: i === 0 ? "MeetingRoom" : "DayOffice" });
  for (let first = 0; first < 21; first += 7) await Promise.all(Array.from({ length: 7 }, (_, i) => addUnit(first + i)));

  await page.goto(`/units?property=${property.id}`);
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
  const { id: property, nameEn } = await newProperty(page, (await newCompany(page)).id);
  await page.goto(`/properties/${property}/edit`);
  await page.getByLabel("City").fill("Dokki");

  const current = await read(page, `properties/${property}`);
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
  const { id: property, nameAr, nameEn } = await newProperty(page, (await newCompany(page)).id);
  await page.goto(`/properties/${property}`);
  await expect(page.locator("html")).toHaveAttribute("dir", "rtl");
  await expect(page.getByRole("heading", { name: nameAr })).toBeVisible();
  const sidebar = (await page.locator(".sidebar").boundingBox())!;
  expect(sidebar.x).toBeGreaterThan(600);
  await page.getByRole("button", { name: "English" }).click();
  await expect(page.getByRole("heading", { name: nameEn, exact: true })).toBeVisible();
  await expect(page.locator("html")).toHaveAttribute("dir", "ltr");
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
