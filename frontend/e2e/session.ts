import { expect, type BrowserContext, type Page } from "@playwright/test";
import { stack } from "./stack";

export async function useLanguage(context: BrowserContext, language: "ar" | "en") {
  await context.addCookies([{ name: "bs_locale", value: language, url: stack.portalUrl }]);
}

export async function signIn(page: Page, language: "ar" | "en" = "en", account = stack.admin) {
  await useLanguage(page.context(), language);
  await page.goto("/sign-in");
  await page.locator("input[type=email]").fill(account.email);
  await page.locator("input[type=password]").fill(account.password);
  await page.locator("button[type=submit]").click();
  await expect(page.locator(".shell")).toBeVisible({ timeout: 20_000 }); // The first sign-in warms up both servers.
}

/** Super admins may not change customers or agreements. Carries on as one who may do everything in this company as well. */
export async function workIn(page: Page, organizationId: string, language: "ar" | "en" = "en") {
  const roles: { permissions: string[] }[] = (await (await page.request.get("/api/v1/roles")).json()).data;
  const everything = unique("Everything");
  await create(page, "roles", { name: everything, permissions: [...new Set(roles.flatMap((x) => x.permissions))] });
  const account = { email: `${unique("everything").toLowerCase()}@e2e.local`, password: "First-Passw0rd" };
  const organizationRoles = [{ organizationId, roles: [everything] }];
  await create(page, "users", { ...account, fullName: "All-round person", preferredLanguage: language, roles: ["SuperAdmin"], organizationRoles });
  await page.context().clearCookies();
  await signIn(page, language, account);
}

/** Prepares records through the portal's own proxy, as the signed-in user. */
export async function create(page: Page, path: string, data: unknown): Promise<string> {
  const response = await page.request.post(`/api/v1/${path}`, { data, headers: { origin: stack.portalUrl } });
  expect(response.status(), await response.text()).toBe(201);
  return (await response.json()).data;
}

export const unique = (prefix: string) => `${prefix}-${Math.random().toString(36).slice(2, 8).toUpperCase()}`;
