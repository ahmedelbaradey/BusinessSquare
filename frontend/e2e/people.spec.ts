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

async function newUser(page: Page, role: string, organizationIds: string[] = []) {
  const [email, fullName] = [`${unique("user").toLowerCase()}@e2e.local`, unique("Person")];
  const id = await create(page, "users", { fullName, email, preferredLanguage: "en", password, roles: [role], organizationIds });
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
  await page.getByLabel(company).check();
  await save(page);
  await expect(page.getByRole("group", { name: "Roles" }).getByRole("alert")).toBeVisible();
  await page.getByLabel(role).check();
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
  const user = await newUser(page, "Finance", [first.id]);
  const theirs = await signInAs(browser, user.email);

  await page.goto(`/users/${user.id}`);
  await page.getByRole("main").getByRole("link", { name: "Edit" }).click();
  await page.getByLabel("Full name").fill("Mona Adel");
  await page.getByLabel("Phone").fill("0100200300");
  await save(page);
  await expect(page.getByRole("heading", { name: "Mona Adel" })).toBeVisible();
  await expect(page.getByText("0100200300")).toBeVisible();

  const dialog = page.getByRole("dialog");
  await page.getByRole("button", { name: "Change organizations" }).click();
  await expect(dialog.getByLabel(first.name)).toBeChecked();
  await dialog.getByLabel(first.name).uncheck();
  await dialog.getByLabel(second.name).check();
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog).toHaveCount(0); // Saved. Until then the dialog shows the same names.
  await expect(page.getByText(second.name)).toBeVisible();
  await theirs.goto("/organizations");
  await expect(theirs.getByText(second.name)).toBeVisible();
  await expect(theirs.getByText(first.name)).toHaveCount(0);

  await page.getByRole("button", { name: "Change roles" }).click();
  await dialog.getByLabel("Finance").uncheck();
  await dialog.getByLabel("Branch manager").check();
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog).toHaveCount(0);
  await expect(page.getByRole("main").getByText("Branch manager")).toBeVisible();
  await theirs.goto("/units");
  await expect(theirs).toHaveURL(/sign-in/);
});

test("a tenant is registered, gets a member and is suspended", async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const [member, clerk] = [await newUser(page, "TenantEmployee"), await newUser(page, "Finance", [company.id])];
  const tenant = unique("Startup");

  await page.goto("/tenants");
  await page.getByRole("link", { name: "Add tenant" }).click();
  await page.getByLabel("Name in Arabic").fill("شركة ناشئة");
  await page.getByLabel("Name in English").fill(tenant);
  await page.getByLabel("Contact email").fill("not an email");
  await save(page);
  await expect(page.locator("form [role=alert]").first()).toBeVisible();
  await page.getByLabel("Served by").selectOption({ label: company.name });
  await page.getByLabel("Contact email").fill("hello@startup.example");
  await save(page);
  await expect(page.getByRole("heading", { name: tenant })).toBeVisible();
  await expect(page.getByText(company.name)).toBeVisible();

  const dialog = page.getByRole("dialog");
  await page.getByRole("button", { name: "Add member" }).click();
  await dialog.getByLabel("Email").fill("nobody@e2e.local");
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByRole("alert")).toContainText("User not found");
  await dialog.getByLabel("Email").fill(member.email);
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(page.getByRole("row", { name: member.fullName })).toContainText("Employee");

  const reader = await signInAs(browser, clerk.email);
  await reader.goto(page.url());
  await expect(reader.getByText(member.email)).toBeVisible();
  await expect(reader.getByRole("main").getByRole("button")).toHaveCount(0);
  await expect(reader.getByRole("main").getByRole("link", { name: "Edit" })).toHaveCount(0);

  await page.getByRole("button", { name: "Remove" }).click();
  await dialog.getByRole("button", { name: "Remove" }).click();
  await expect(page.getByText("No members yet")).toBeVisible();
  await page.getByRole("main").getByRole("link", { name: "Edit" }).click();
  await page.getByLabel("Status").selectOption("Suspended");
  await save(page);
  await expect(page.locator(".badge", { hasText: "Suspended" })).toBeVisible();
});

test("someone replaces the password they were given", async ({ page, browser }) => {
  await signIn(page);
  const user = await newUser(page, "Finance");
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
