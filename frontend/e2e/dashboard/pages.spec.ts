import { expect, test, type Page } from "@playwright/test";
import { expectNoBarriers, expectToFit } from "../support/barriers";
import { addressOf, pagesOf } from "../support/pages";
import { newCompany, newRoleForEverything, newUser, workIn } from "../support/people";
import { newProperty, publishUnit } from "../support/portfolio";
import { create, read, signIn, signInAs, unique, useLanguage } from "../support/session";
import { stack } from "../support/stack";
import { watchForTrouble } from "../support/trouble";
import { assignLead, findLead, requestViewing } from "../support/visitors";

const routes = pagesOf("admin-dashboard/src/app");

/** One record of every kind, all in one company. Requests and viewings belong to `employee`. */
async function oneOfEach(page: Page, company: string, employee: string) {
  const property = await newProperty(page, company);
  const unit = await publishUnit(page, property.floor, 55);
  const owners = await create(page, "owners", { organizationId: company, details: { type: "Individual", nameAr: "مالك", nameEn: unique("Owner") } });
  const tenants = await create(page, "tenants", { servicingOrganizationId: company, nameAr: "مستأجر", nameEn: unique("Tenant") });
  const lead = await findLead(page, (await requestViewing(page, unit.id)).name);
  await assignLead(page, lead, employee);
  const viewing = await create(page, `leads/${lead}/viewings`, { startsAt: "2099-01-05T10:00:00+02:00", employeeId: employee });
  const role = (await read(page, "roles")).find((x: { name: string }) => x.name === "Finance").id;
  return { properties: property.id, units: unit.id, owners, tenants, leads: lead, "my-leads": lead, viewings: viewing, "my-viewings": viewing, organizations: company, users: employee, roles: role };
}

for (const language of ["en", "ar"] as const)
  for (const [screen, size] of [["desktop", { width: 1280, height: 800 }], ["phone", { width: 360, height: 800 }]] as const)
    test(`every page opens without errors or barriers, and fits: ${language}, ${screen}`, { tag: "@own-server" }, async ({ page }) => {
      test.setTimeout(360_000); // All pages of the dashboard in one sign-in.
      await page.setViewportSize(size);
      await useLanguage(page.context(), language);
      await page.goto("/sign-in");
      await expectNoBarriers(page, "/sign-in");

      await signIn(page, language);
      const company = (await newCompany(page)).id;
      const me = await workIn(page, company, language);
      const records = await oneOfEach(page, company, me.id);
      await expect.poll(async () => (await page.request.get(`/api/v1/my-leads/${records["my-leads"]}`)).status()).toBe(200);

      const trouble = watchForTrouble(page, stack.dashboardUrl);
      for (const route of routes) {
        await page.goto(addressOf(route, records));
        await expectNoBarriers(page, route);
        await expect(page.getByRole("main").getByRole("alert"), route).toHaveCount(0);
        await expectToFit(page, route);
        expect(trouble, route).toEqual([]);
      }
    });

test("an address copied from another company opens nothing", { tag: "@own-server" }, async ({ page, browser }) => {
  await signIn(page);
  const [theirs, mine] = [await newCompany(page), await newCompany(page)];
  const owner = await workIn(page, theirs.id);
  const records = await oneOfEach(page, theirs.id, owner.id);
  const outsider = await signInAs(browser, (await newUser(page, { places: { [mine.id]: [await newRoleForEverything(page)] } })).email);
  const isShared = (route: string) => route.startsWith("/roles/"); // Roles belong to no company.
  for (const route of routes.filter((x) => x.includes("[id]") && !isShared(x))) {
    await outsider.goto(addressOf(route, records));
    await expect(outsider.getByRole("main").getByRole("alert"), route).toBeVisible();
    await expect(outsider.getByRole("main").locator("form, table, .card"), route).toHaveCount(0);
  }
  await outsider.goto(`/roles/${records.roles}/edit`);
  await outsider.getByRole("button", { name: "Save" }).click();
  await expect(outsider.locator("form [role=alert]")).toContainText("permission"); // Only super admins change them.
});
