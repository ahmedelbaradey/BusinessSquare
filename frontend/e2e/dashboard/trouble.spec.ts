import { expect, test } from "@playwright/test";
import { newCompany, newUser } from "../support/people";
import { newProperty, newUnit } from "../support/portfolio";
import { password, read, signIn, signInAs, trySignIn, unique, useLanguage } from "../support/session";

test("a list that fails to load says so and can be tried again", async ({ page }) => {
  await signIn(page);
  const unit = await newUnit(page, (await newProperty(page, (await newCompany(page)).id)).floor);
  const main = page.getByRole("main");
  await page.route("**/api/v1/units?*", (route) => route.fulfill({ status: 503, json: { statusCode: 503, succeeded: false, code: "common.service_unavailable", message: null } }));
  await page.goto(`/units?search=${unit.code}`);
  await expect(main.getByRole("alert")).toContainText("The service is temporarily unavailable.");
  await page.unrouteAll();
  await page.route("**/api/v1/units?*", (route) => route.abort());
  await main.getByRole("button", { name: "Try again" }).click();
  await expect(main.getByRole("alert")).toContainText("Check your connection and try again.");
  await page.unrouteAll();
  await main.getByRole("button", { name: "Try again" }).click();
  await expect(main.getByRole("link", { name: unit.code })).toBeVisible();
});

test("a form keeps what was typed when saving fails, and saves once however often it is clicked", async ({ page }) => {
  await signIn(page);
  await page.goto("/organizations/new");
  const name = unique("Company");
  await page.getByLabel("Code").fill(unique("ORG"));
  await page.getByLabel("Name in Arabic").fill("شركة");
  await page.getByLabel("Name in English").fill(name);
  await page.route("**/api/v1/organizations", (route) => route.abort());
  await page.getByRole("button", { name: "Save" }).click();
  await expect(page.locator("form [role=alert]")).toContainText("Check your connection and try again.");
  await expect(page.getByLabel("Name in English")).toHaveValue(name);
  await page.unrouteAll();

  let sent = 0;
  await page.route("**/api/v1/organizations", async (route) => {
    sent += 1;
    await new Promise((resolve) => setTimeout(resolve, 500)); // Time enough for an impatient second click.
    await route.continue();
  });
  await page.getByRole("button", { name: "Save" }).dblclick();
  await expect(page).toHaveURL(/\/organizations$/);
  expect(sent).toBe(1);
  expect((await read(page, `organizations?search=${name}`)).totalCount).toBe(1);
});

test("an address that is wrong is explained", async ({ page }) => {
  await signIn(page);
  for (const path of [`/units/${crypto.randomUUID()}`, "/units/not-an-id", `/tenants/${crypto.randomUUID()}/edit`]) {
    await page.goto(path);
    await expect(page.getByRole("main").getByRole("alert"), path).toBeVisible();
  }
  expect((await page.goto("/no-such-page"))!.status()).toBe(404);
});

test("signing in never leads to another site", async ({ page }) => {
  await useLanguage(page.context(), "en");
  const user = await test.step("somebody who signs in through a crafted link", async () => {
    await signIn(page);
    const made = await newUser(page, { places: { [(await newCompany(page)).id]: ["Management"] } });
    await page.context().clearCookies({ name: /^bs_(access|refresh)$/ });
    return made;
  });
  for (const next of ["https://evil.example/", "//evil.example/", "/\\evil.example/"]) {
    await page.goto(`/sign-in?next=${encodeURIComponent(next)}`);
    await page.getByLabel("Email").fill(user.email);
    await page.getByLabel("Password").fill(password);
    const answer = page.waitForResponse((x) => x.url().endsWith("/api/session/sign-in"));
    await page.getByRole("button", { name: "Sign in" }).click();
    expect((await answer).status()).toBe(200);
    await expect(page.locator(".shell")).toBeVisible();
    expect(new URL(page.url()).pathname, next).toBe("/");
    await page.context().clearCookies({ name: /^bs_(access|refresh)$/ });
  }
});

test("many wrong passwords do not reveal whether an account exists", async ({ page, browser }) => {
  await signIn(page);
  const user = await newUser(page, { places: { [(await newCompany(page)).id]: ["Finance"] } });
  const stranger = await (await browser.newContext({ baseURL: new URL(page.url()).origin })).newPage();
  await useLanguage(stranger.context(), "en");
  const answers: string[] = [];
  for (const email of [user.email, "nobody@e2e.local"]) {
    await trySignIn(stranger, email, "Wrong-Passw0rd");
    answers.push((await stranger.locator("form [role=alert]").textContent())!);
  }
  expect(answers[0]).toBe(answers[1]);
  await signInAs(browser, user.email); // One mistake does not lock them out.
});
