import { expect, test } from "@playwright/test";
import { newCompany, newUser } from "../support/people";
import { newProperty, publishUnit } from "../support/portfolio";
import { signIn, signInAs, unique } from "../support/session";
import { beginViewing, newPhone, visit } from "../support/visitors";

/** The whole business in one story: both web apps, five people, one office. */
test("a visitor finds an office, sees it, and moves in", { tag: "@own-server" }, async ({ page, browser }) => {
  test.slow();
  await signIn(page);
  const company = await newCompany(page);
  const [city, towerName] = [unique("City"), unique("Tower")];
  const { floor } = await newProperty(page, company.id, { city, nameEn: towerName });
  const office = await publishUnit(page, floor, 120);
  const hire = (role: string) => newUser(page, { places: { [company.id]: [role] } });
  const [manager, sara, service, director] = [await hire("LeasingManager"), await hire("Sales"), await hire("CustomerService"), await hire("Management")];

  const visitor = await visit(browser);
  const name = unique("Mona");
  await test.step("A visitor finds the office and asks to see it", async () => {
    await visitor.goto(`/en/spaces?city=${city}`);
    await visitor.getByRole("link", { name: office.code }).click();
    await visitor.getByRole("link", { name: "Request a viewing" }).click();
    await visitor.getByLabel("Name").fill(name);
    await visitor.getByRole("textbox", { name: "Phone" }).fill(newPhone());
    await visitor.getByLabel("Company, optional").fill("Nile Startup");
    await visitor.getByRole("button", { name: "Send request" }).click();
    await expect(visitor.getByRole("heading", { name: "Request received" })).toBeVisible();
  });

  const desk = await signInAs(browser, manager.email);
  await test.step("The leasing manager gives it to Sara", async () => {
    await desk.getByRole("link", { name: "Leads" }).click();
    await desk.getByRole("link", { name }).click();
    await desk.getByRole("button", { name: "Assign lead" }).click();
    await desk.getByRole("dialog").getByLabel("Employee").selectOption({ label: sara.fullName });
    await desk.getByRole("dialog").getByRole("button", { name: "Assign lead" }).click();
    await expect(desk.getByRole("main").getByText(sara.fullName, { exact: true })).toBeVisible();
  });

  await test.step("Sara shows the office, and the visitor likes it", async () => {
    const hers = await signInAs(browser, sara.email);
    await hers.getByRole("link", { name }).click();
    await hers.waitForURL(/my-leads\/.+/);
    const viewing = await beginViewing(hers, new URL(hers.url()).pathname.split("/").pop()!);
    await hers.goto(`/my-viewings/${viewing}`);
    await hers.getByRole("button", { name: "Record outcome" }).click();
    await hers.getByLabel("Outcome *").selectOption({ label: "Interested" });
    await hers.getByRole("dialog").getByRole("button", { name: "Record outcome" }).click();
    await expect(hers.locator(".badge", { hasText: "Interested" })).toBeVisible();
  });

  await test.step("The office is reserved and leaves the website at once", async () => {
    await desk.goto(`/units/${office.id}`);
    await desk.getByRole("button", { name: "Set to Reserved" }).click();
    await expect(desk.getByRole("group", { name: "Commercial" }).getByText("Reserved", { exact: true })).toBeVisible();
    await visitor.goto(`/en/spaces?city=${city}`);
    await expect(visitor.getByText("No space matches these filters.")).toBeVisible();
    await visitor.goto(`/en/spaces/${office.id}`);
    await expect(visitor.getByRole("heading", { level: 1 })).toHaveText("This office is no longer available.");
  });

  await test.step("Customer service registers the new tenant", async () => {
    const counter = await signInAs(browser, service.email);
    const tenant = unique("Nile Startup");
    await counter.goto("/tenants/new");
    await counter.getByLabel("Name in Arabic").fill("شركة النيل الناشئة");
    await counter.getByLabel("Name in English").fill(tenant);
    await counter.getByLabel("Served by").selectOption({ label: company.name });
    await counter.getByRole("button", { name: "Save" }).click();
    await expect(counter.getByRole("heading", { name: tenant })).toBeVisible();
  });

  await test.step("They sign and move in, and management sees a full building", async () => {
    for (const status of ["Signed, before handover", "Occupied"]) await desk.getByRole("button", { name: `Set to ${status}` }).click();
    await expect(desk.getByRole("group", { name: "Commercial" }).getByText("Occupied", { exact: true })).toBeVisible();
    const overview = await signInAs(browser, director.email);
    await expect(overview.getByTestId("occupancy-rate")).toContainText("100");
    await expect(overview.locator(".stat", { hasText: "Occupied units" }).locator("dd")).toHaveText("1");
    await expect(overview.locator(".stat", { hasText: "Available units" }).locator("dd")).toHaveText("0");
  });
});
