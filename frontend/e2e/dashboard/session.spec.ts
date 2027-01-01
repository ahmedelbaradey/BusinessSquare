import { expect, test } from "@playwright/test";
import { signIn, useLanguage } from "../support/session";
import { stack } from "../support/stack";

test("a visitor is sent to sign-in and back to the page they wanted", async ({ page, context }) => {
  await useLanguage(context, "en");
  await page.goto("/units?availability=Open");
  await expect(page).toHaveURL(/\/sign-in\?next=/);
  await page.getByLabel("Email").fill(stack.admin.email);
  await page.getByLabel("Password").fill(stack.admin.password);
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page).toHaveURL(/\/units\?availability=Open$/);
});

test("a wrong password is explained in the user's language", async ({ page, context }) => {
  await useLanguage(context, "ar");
  await page.goto("/sign-in");
  await expect(page.locator("html")).toHaveAttribute("dir", "rtl");
  await page.getByLabel("البريد الإلكتروني").fill("nobody@e2e.local");
  await page.getByLabel("كلمة المرور").fill("wrong");
  await page.getByRole("button", { name: "تسجيل الدخول" }).click();
  await expect(page.locator("form [role=alert]")).toContainText("كلمة المرور");
});

test("tokens stay out of reach of page scripts", async ({ page, context }) => {
  await signIn(page);
  expect(await page.evaluate(() => document.cookie)).not.toContain("bs_access");
  const tokens = (await context.cookies()).filter((x) => x.name === "bs_access" || x.name === "bs_refresh");
  expect(tokens.map((x) => [x.httpOnly, x.sameSite])).toEqual([[true, "Lax"], [true, "Lax"]]);
  for (const path of ["sign-in", "refresh", "Refresh"])
    expect((await page.request.post(`/api/v1/auth/${path}`, { data: {}, headers: { origin: stack.dashboardUrl } })).status()).toBe(404);
});

test("another site cannot act for a signed-in user", async ({ page }) => {
  await signIn(page);
  for (const headers of [{ origin: "https://evil.example" }, {}] as Record<string, string>[]) {
    const response = await page.request.post("/api/v1/organizations", { data: {}, headers });
    expect(response.status()).toBe(403);
  }
});

test("an expired access token is renewed once, even for many requests together", async ({ page, context }) => {
  await signIn(page);
  await context.clearCookies({ name: "bs_access" });
  await page.reload();
  await expect(page.getByRole("heading", { name: "Dashboard" })).toBeVisible();
  await context.clearCookies({ name: "bs_access" });
  const statuses = await page.evaluate(() =>
    Promise.all(["auth/me", "units", "properties", "owners", "dashboard/summary"].map(async (x) => (await fetch(`/api/v1/${x}`)).status)),
  );
  expect(statuses).toEqual([200, 200, 200, 200, 200]);
});

test("a session ended elsewhere leads back to sign-in, not to an endless wait", async ({ page, context, browser }) => {
  await signIn(page);
  const elsewhere = await browser.newContext();
  await elsewhere.addCookies(await context.cookies());
  const ended = await elsewhere.request.post(`${stack.dashboardUrl}/api/session/sign-out`, { headers: { origin: stack.dashboardUrl } });
  expect(ended.status()).toBe(200);
  await elsewhere.close();
  await page.getByRole("link", { name: "Units" }).click();
  await expect(page).toHaveURL(/\/sign-in\?next=%2Funits/);
});

test("signing out ends the session on the server", async ({ page, context }) => {
  await signIn(page);
  const before = await context.cookies();
  await page.getByRole("button", { name: "Sign out" }).click();
  await expect(page).toHaveURL(/\/sign-in$/);
  await context.addCookies(before);
  expect((await page.request.get("/api/v1/auth/me")).status()).toBe(401);
});
