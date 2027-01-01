import type { Page } from "@playwright/test";
import { create, password, read, signIn, unique, type Language } from "./session";

type Hiring = { roles?: string[]; places?: Record<string, string[]>; language?: Language };

/** Someone with roles in companies and branches (`places`, by id), or with roles that belong to none. */
export async function newUser(page: Page, { roles = [], places = {}, language = "en" }: Hiring) {
  const [email, fullName] = [`${unique("user").toLowerCase()}@e2e.local`, unique("Person")];
  const organizationRoles = Object.entries(places).map(([organizationId, held]) => ({ organizationId, roles: held }));
  const id = await create(page, "users", { fullName, email, preferredLanguage: language, password, roles, organizationRoles });
  return { id, email, fullName };
}

export async function newCompany(page: Page) {
  const name = unique("Company");
  return { name, id: await create(page, "organizations", { code: unique("ORG"), nameAr: "شركة", nameEn: name }) };
}

/** A role that may do all that anyone may do inside a company. */
export async function newRoleForEverything(page: Page) {
  const roles: { permissions: string[] }[] = await read(page, "roles");
  const name = unique("Everything");
  await create(page, "roles", { name, permissions: [...new Set(roles.flatMap((x) => x.permissions))] });
  return name;
}

/** Super admins may not change customers or agreements. Carries on as one who may do everything in this company as well. */
export async function workIn(page: Page, organizationId: string, language: Language = "en") {
  const places = { [organizationId]: [await newRoleForEverything(page)] };
  const user = await newUser(page, { roles: ["SuperAdmin"], places, language });
  await page.context().clearCookies();
  await signIn(page, language, { email: user.email, password });
  return user;
}
