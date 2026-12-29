import { expect, type Browser, type Page } from "@playwright/test";
import { create, unique, useLanguage } from "./session";
import { stack } from "./stack";

export const password = "First-Passw0rd";

/** Signs someone in on a device of their own. */
export async function signInAs(browser: Browser, email: string, secret = password) {
  const page = await (await browser.newContext({ baseURL: stack.portalUrl })).newPage();
  await useLanguage(page.context(), "en");
  await trySignIn(page, email, secret);
  await expect(page.locator(".sidebar nav")).toBeVisible();
  return page;
}

export async function trySignIn(page: Page, email: string, secret: string) {
  await page.goto("/sign-in");
  await page.getByLabel("Email").fill(email);
  await page.getByLabel("Password").fill(secret);
  await page.getByRole("button", { name: "Sign in" }).click();
}

type Hiring = { roles?: string[]; places?: Record<string, string[]> };

/** Someone with roles in companies and branches (`places`, by id), or with roles that belong to none. */
export async function newUser(page: Page, { roles = [], places = {} }: Hiring) {
  const [email, fullName] = [`${unique("user").toLowerCase()}@e2e.local`, unique("Person")];
  const organizationRoles = Object.entries(places).map(([organizationId, held]) => ({ organizationId, roles: held }));
  const id = await create(page, "users", { fullName, email, preferredLanguage: "en", password, roles, organizationRoles });
  return { id, email, fullName };
}

export const newCompany = async (page: Page) => {
  const name = unique("Company");
  return { name, id: await create(page, "organizations", { code: unique("ORG"), nameAr: "شركة", nameEn: name }) };
};
