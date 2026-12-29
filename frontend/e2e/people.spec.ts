import { expect, test, type Browser, type Page } from "@playwright/test";
import { create, signIn, unique, useLanguage } from "./session";
import { stack } from "./stack";

const password = "First-Passw0rd";
const save = (page: Page) => page.getByRole("button", { name: "Save" }).click();

/** Signs someone in on a device of their own. */
async function signInAs(browser: Browser, email: string, secret = password) {
  const page = await (await browser.newContext({ baseURL: stack.portalUrl })).newPage();
  await useLanguage(page.context(), "en");
  await trySignIn(page, email, secret);
  await expect(page.locator(".sidebar nav")).toBeVisible();
  return page;
}

async function trySignIn(page: Page, email: string, secret: string) {
  await page.goto("/sign-in");
  await page.getByLabel("Email").fill(email);
  await page.getByLabel("Password").fill(secret);
  await page.getByRole("button", { name: "Sign in" }).click();
}

type Hiring = { roles?: string[]; places?: Record<string, string[]> };

/** Someone with roles in companies and branches (`places`, by id), or with roles that belong to none. */
async function newUser(page: Page, { roles = [], places = {} }: Hiring) {
  const [email, fullName] = [`${unique("user").toLowerCase()}@e2e.local`, unique("Person")];
  const organizationRoles = Object.entries(places).map(([organizationId, held]) => ({ organizationId, roles: held }));
  const id = await create(page, "users", { fullName, email, preferredLanguage: "en", password, roles, organizationRoles });
  return { id, email, fullName };
}

const newCompany = async (page: Page) => {
  const name = unique("Company");
  return { name, id: await create(page, "organizations", { code: unique("ORG"), nameAr: "شركة", nameEn: name }) };
};

test("a super admin makes a role, hires someone for it, and lets them go", async ({ page, browser }) => {
  await signIn(page);
  const { name: company } = await newCompany(page);

  const role = unique("Receptionist");
  await page.getByRole("link", { name: "Roles" }).click();
  await page.getByRole("link", { name: "Add role" }).click();
  await page.getByLabel("Name").fill(role);
  await page.getByRole("group", { name: "Units" }).getByLabel("View").check();
  await page.getByRole("group", { name: "Tenants" }).getByLabel("View").check();
  await save(page);
  await expect(page.getByRole("row", { name: role })).toContainText("2");

  const [person, email] = [unique("Sara"), `${unique("sara").toLowerCase()}@e2e.local`];
  await page.getByRole("link", { name: "Users" }).click();
  await page.getByRole("link", { name: "Add user" }).click();
  await page.getByLabel("Full name").fill(person);
  await page.getByLabel("Email").fill(email);
  await page.getByLabel("First password").fill("weak");
  await save(page);
  await expect(page.getByText("Choose at least one role.")).toBeVisible();
  await page.getByLabel("Add a company or branch").selectOption({ label: company });
  await save(page);
  const place = page.getByRole("group", { name: company });
  await expect(place.getByRole("alert")).toBeVisible();
  await expect(place.getByLabel("Super admin")).toHaveCount(0);
  await place.getByLabel(role).check();
  await save(page);
  await expect(page.locator("form > [role=alert]")).toContainText("at least 10 characters");
  await page.getByLabel("First password").fill(password);
  await save(page);
  await expect(page.getByRole("heading", { name: person })).toBeVisible();
  await expect(page.getByText(company)).toBeVisible();

  const sara = await signInAs(browser, email);
  await expect(sara.locator(".sidebar nav a")).toHaveText(["Units", "Tenants"]);
  await sara.goto("/users");
  await expect(sara.getByRole("main").getByRole("alert")).toContainText("permission");

  await page.getByRole("button", { name: "Suspend" }).click();
  await page.getByRole("dialog").getByLabel("Reason").fill("Left the company");
  await page.getByRole("dialog").getByRole("button", { name: "Suspend" }).click();
  await expect(page.getByText("Left the company")).toBeVisible();
  await sara.goto("/units");
  await expect(sara).toHaveURL(/sign-in/);
  await trySignIn(sara, email, password);
  await expect(sara.locator("form [role=alert]")).toBeVisible();

  await page.getByRole("button", { name: "Reactivate" }).click();
  await page.getByRole("dialog").getByRole("button", { name: "Reactivate" }).click();
  await expect(page.getByRole("button", { name: "Suspend" })).toBeVisible();
  await trySignIn(sara, email, password);
  await expect(sara.locator(".sidebar nav")).toBeVisible();

  await page.goto("/roles");
  await page.getByRole("row", { name: role }).getByRole("button", { name: "Delete" }).click();
  await page.getByRole("dialog").getByRole("button", { name: "Delete" }).click();
  await expect(page.getByRole("dialog").getByRole("alert")).toBeVisible();
});

test("a user is edited, promoted and moved to another company", async ({ page, browser }) => {
  await signIn(page);
  const [first, second] = [await newCompany(page), await newCompany(page)];
  const user = await newUser(page, { places: { [first.id]: ["Finance"] } });
  const theirs = await signInAs(browser, user.email);

  await page.goto(`/users/${user.id}`);
  await page.getByRole("main").getByRole("link", { name: "Edit" }).click();
  await page.getByLabel("Full name").fill("Mona Adel");
  await page.getByLabel("Phone").fill("0100200300");
  await save(page);
  await expect(page.getByRole("heading", { name: "Mona Adel" })).toBeVisible();
  await expect(page.getByText("0100200300")).toBeVisible();

  const dialog = page.getByRole("dialog");
  await page.getByRole("button", { name: "Change roles" }).click();
  await expect(dialog.getByRole("group", { name: first.name }).getByLabel("Finance")).toBeChecked();
  await dialog.getByRole("button", { name: `Remove ${first.name}` }).click();
  await dialog.getByLabel("Add a company or branch").selectOption({ label: second.name });
  await dialog.getByRole("group", { name: second.name }).getByLabel("Branch manager").check();
  await dialog.getByRole("group", { name: second.name }).getByLabel("Operations manager").check();
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog).toHaveCount(0); // Saved. Until then the dialog shows the same names.
  await expect(page.getByRole("main").getByText("Branch manager, Operations manager")).toBeVisible();
  await expect(page.getByRole("main").getByText(first.name)).toHaveCount(0);

  await theirs.goto("/units");
  await expect(theirs).toHaveURL(/sign-in/);
  const moved = await signInAs(browser, user.email);
  await moved.goto("/organizations");
  await expect(moved.getByText(second.name)).toBeVisible();
  await expect(moved.getByText(first.name)).toHaveCount(0);
});

test("someone manages one branch and only looks at another", async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const branch = async (nameEn: string) => create(page, "organizations", { code: unique("BR"), nameAr: "فرع", nameEn, parentOrganizationId: company.id });
  const property = async (operatorOrganizationId: string, nameEn: string) => {
    const details = { nameAr: "برج", nameEn, governorate: "Cairo", city: "Cairo", addressAr: "شارع", addressEn: "Street" };
    return create(page, "properties", { operatorOrganizationId, code: unique("P"), operatingModel: "CompanyOwned", details });
  };
  const [cairo, giza] = [unique("Cairo"), unique("Giza")];
  const [cairoId, gizaId] = [await branch(cairo), await branch(giza)];
  const [cairoTower, gizaTower] = [await property(cairoId, "Cairo Tower"), await property(gizaId, "Giza Tower")];
  const user = await newUser(page, { places: { [cairoId]: ["BranchManager"], [gizaId]: ["CustomerService"] } });

  const theirs = await signInAs(browser, user.email);
  const main = theirs.getByRole("main");
  await theirs.goto(`/properties/${cairoTower}`);
  await expect(main.getByRole("link", { name: "Edit" })).toBeVisible();
  await theirs.goto(`/properties/${gizaTower}`);
  await expect(theirs.getByRole("heading", { name: "Giza Tower" })).toBeVisible();
  await expect(main.getByRole("link", { name: "Edit" })).toHaveCount(0);
  await expect(main.getByRole("button", { name: "Add building" })).toHaveCount(0);

  await theirs.goto("/tenants/new");
  const servedBy = theirs.getByLabel("Served by");
  await expect(servedBy.getByRole("option", { name: giza })).toBeAttached();
  await expect(servedBy.getByRole("option", { name: cairo })).toHaveCount(0);
});

test("each role finds its own pages in the menu", async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const open = async (role: string) => signInAs(browser, (await newUser(page, { places: { [company.id]: [role] } })).email);
  const menu = (theirs: Page) => theirs.locator(".sidebar nav a").allTextContents();

  const finance = await open("Finance");
  expect(await menu(finance)).toEqual(["Dashboard", "Tenants", "Owners", "Organizations"]);

  const sales = await open("Sales");
  await expect(sales).toHaveURL(/organizations/);
  expect(await menu(sales)).toEqual(["Organizations"]);

  const management = await open("Management");
  expect(await menu(management)).toEqual(["Dashboard", "Properties", "Units", "Tenants", "Owners", "Organizations", "Users", "Roles"]);
  const main = management.getByRole("main");
  await management.goto("/users");
  await expect(main.getByRole("row")).toHaveCount(4); // The heading and the three people of this company.
  await expect(main.getByRole("link", { name: "Add user" })).toHaveCount(0);
  await main.getByRole("row", { name: /Sales/ }).getByRole("link").click();
  await expect(main.getByText(company.name)).toBeVisible();
  await expect(main.getByRole("button", { name: "Change roles" })).toHaveCount(0);
  await management.goto("/roles");
  await expect(main.getByText("Customer service")).toBeVisible();
  await expect(main.getByRole("link", { name: "Finance" })).toHaveCount(0);
});

test("a tenant is registered, gets a member and is suspended", async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const member = await newUser(page, { roles: ["TenantEmployee"] });
  const [service, manager] = [await newUser(page, { places: { [company.id]: ["CustomerService"] } }), await newUser(page, { places: { [company.id]: ["Management"] } })];
  const desk = await signInAs(browser, service.email);
  const tenant = unique("Startup");

  await desk.goto("/tenants");
  await desk.getByRole("link", { name: "Add tenant" }).click();
  await desk.getByLabel("Name in Arabic").fill("شركة ناشئة");
  await desk.getByLabel("Name in English").fill(tenant);
  await desk.getByLabel("Contact email").fill("not an email");
  await save(desk);
  await expect(desk.locator("form [role=alert]").first()).toBeVisible();
  await desk.getByLabel("Served by").selectOption({ label: company.name });
  await desk.getByLabel("Contact email").fill("hello@startup.example");
  await save(desk);
  await expect(desk.getByRole("heading", { name: tenant })).toBeVisible();
  await expect(desk.getByText(company.name)).toBeVisible();

  const dialog = desk.getByRole("dialog");
  await desk.getByRole("button", { name: "Add member" }).click();
  await dialog.getByLabel("Email").fill("nobody@e2e.local");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByRole("alert")).toContainText("User not found");
  await dialog.getByLabel("Email").fill(member.email);
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(desk.getByRole("row", { name: member.fullName })).toContainText("Employee");

  const reader = await signInAs(browser, manager.email);
  await reader.goto(desk.url());
  await expect(reader.getByText(member.email)).toBeVisible();
  await expect(reader.getByRole("main").getByRole("button")).toHaveCount(0);
  await expect(reader.getByRole("main").getByRole("link", { name: "Edit" })).toHaveCount(0);

  await desk.getByRole("button", { name: "Remove" }).click();
  await dialog.getByRole("button", { name: "Remove" }).click();
  await expect(desk.getByText("No members yet")).toBeVisible();
  await desk.getByRole("main").getByRole("link", { name: "Edit" }).click();
  await desk.getByLabel("Status").selectOption("Suspended");
  await save(desk);
  await expect(desk.locator(".badge", { hasText: "Suspended" })).toBeVisible();
});

test("someone replaces the password they were given", async ({ page, browser }) => {
  await signIn(page);
  const user = await newUser(page, { places: { [(await newCompany(page)).id]: ["Finance"] } });
  const [desk, phone] = [await signInAs(browser, user.email), await signInAs(browser, user.email)];
  const next = "My-0wn-Passw0rd";

  await desk.getByRole("link", { name: user.fullName }).click();
  const change = async (current: string, repeated: string) => {
    await desk.getByLabel("Current password").fill(current);
    await desk.getByLabel("New password *", { exact: true }).fill(next);
    await desk.getByLabel("Repeat the new password").fill(repeated);
    await save(desk);
  };
  await change(password, "something else");
  await expect(desk.getByText("The two new passwords are not the same.")).toBeVisible();
  await change("wrong", next);
  await expect(desk.locator("form [role=alert]")).toBeVisible();
  await change(password, next);
  await expect(desk.getByRole("status")).toContainText("Your password was changed");

  await phone.goto("/units");
  await expect(phone).toHaveURL(/sign-in/);
  await desk.goto("/organizations");
  await expect(desk.locator(".sidebar nav")).toBeVisible();
  await signInAs(browser, user.email, next);
});
