import { expect, type Browser, type BrowserContext, type Page } from "@playwright/test";
import { stack } from "./stack";

export type Language = "ar" | "en";

/** Anyone hired by the tests signs in with this. */
export const password = "First-Passw0rd";

export const unique = (prefix: string) => `${prefix}-${Math.random().toString(36).slice(2, 8).toUpperCase()}`;

export async function useLanguage(context: BrowserContext, language: Language) {
  await context.addCookies([{ name: "bs_locale", value: language, url: stack.dashboardUrl }]);
}

/** Fills in the sign-in page and sends it, whatever the answer will be. */
export async function trySignIn(page: Page, email: string, secret: string) {
  await page.goto("/sign-in");
  await page.locator("input[type=email]").fill(email);
  await page.locator("input[type=password]").fill(secret);
  while (true) {
    const answer = page.waitForResponse((x) => x.url().endsWith("/api/session/sign-in"));
    await page.locator("button[type=submit]").click();
    if ((await answer).status() !== 429) return;
    await page.waitForTimeout(20_000); // A real server limits sign-ins per minute.
  }
}

export async function signIn(page: Page, language: Language = "en", account = stack.admin) {
  await useLanguage(page.context(), language);
  await trySignIn(page, account.email, account.password);
  await expect(page.locator(".shell")).toBeVisible({ timeout: 20_000 }); // The first sign-in warms up both servers.
}

const computer = { viewport: { width: 1280, height: 800 }, isMobile: false, hasTouch: false, userAgent: undefined };

/** Signs someone in on a computer of their own, also while the visitors of the test are on a phone. */
export async function signInAs(browser: Browser, email: string, secret = password) {
  const page = await (await browser.newContext({ ...computer, baseURL: stack.dashboardUrl })).newPage();
  await signIn(page, "en", { email, password: secret });
  return page;
}

/** Reads a record through the dashboard's own proxy, as the signed-in user. */
export async function read(page: Page, path: string) {
  const response = await page.request.get(`/api/v1/${path}`);
  expect(response.status(), `${path}: ${await response.text()}`).toBe(200);
  return (await response.json()).data;
}

/** Prepares a record the same way, and gives back its id. */
export async function create(page: Page, path: string, data: unknown): Promise<string> {
  const response = await page.request.post(`/api/v1/${path}`, { data, headers: { origin: stack.dashboardUrl } });
  expect(response.status(), `${path}: ${await response.text()}`).toBe(201);
  return (await response.json()).data;
}

/** Changes one the same way, in the version it has now. */
export async function change(page: Page, record: string, what: string, data: object, method: "PUT" | "POST" = "PUT") {
  const { version } = await read(page, record);
  const response = await page.request.fetch(`/api/v1/${record}/${what}`, { method, data: { ...data, version }, headers: { origin: stack.dashboardUrl } });
  expect(response.status(), `${record}/${what}: ${await response.text()}`).toBe(200);
}
