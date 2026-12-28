import { expect, type BrowserContext, type Page } from "@playwright/test";
import { stack } from "./stack";

export async function useLanguage(context: BrowserContext, language: "ar" | "en") {
  await context.addCookies([{ name: "bs_locale", value: language, url: stack.portalUrl }]);
}

export async function signIn(page: Page, language: "ar" | "en" = "en") {
  await useLanguage(page.context(), language);
  await page.goto("/sign-in");
  await page.locator("input[type=email]").fill(stack.admin.email);
  await page.locator("input[type=password]").fill(stack.admin.password);
  await page.locator("button[type=submit]").click();
  await expect(page.locator(".sidebar nav")).toBeVisible({ timeout: 20_000 }); // The first sign-in warms up both servers.
}

/** Prepares records through the portal's own proxy, as the signed-in user. */
export async function create(page: Page, path: string, data: unknown): Promise<string> {
  const response = await page.request.post(`/api/v1/${path}`, { data, headers: { origin: stack.portalUrl } });
  expect(response.status(), await response.text()).toBe(201);
  return (await response.json()).data;
}

export const unique = (prefix: string) => `${prefix}-${Math.random().toString(36).slice(2, 8).toUpperCase()}`;
