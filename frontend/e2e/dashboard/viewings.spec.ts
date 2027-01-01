import { expect, test, type Browser, type Page } from "@playwright/test";
import { expectNoBarriers, expectToFit } from "../support/barriers";
import { newCompany, newUser } from "../support/people";
import { newProperty, publishUnit } from "../support/portfolio";
import { create, password, signIn, signInAs, useLanguage } from "../support/session";
import { stack } from "../support/stack";
import { assignLead, beginViewing, findLead, international, requestViewing } from "../support/visitors";

/** A visitor's request that already belongs to a sales employee, and the people around it. */
async function assignedLead(page: Page) {
  await signIn(page);
  const company = await newCompany(page);
  const unit = await publishUnit(page, (await newProperty(page, company.id)).floor, 55);
  const hire = (role: string) => newUser(page, { places: { [company.id]: [role] } });
  const [manager, sara, omar] = [await hire("LeasingManager"), await hire("Sales"), await hire("Sales")];
  const visitor = await requestViewing(page, unit.id);
  return { unit, manager, sara, omar, visitor };
}

/** Signs in on a computer whose clock is set to New York, to see that times stay Egyptian. */
async function signInFromAbroad(browser: Browser, email: string) {
  const page = await (await browser.newContext({ baseURL: stack.dashboardUrl, timezoneId: "America/New_York" })).newPage();
  await signIn(page, "en", { email, password });
  return page;
}

test("a viewing is planned, moved and done", { tag: "@own-server" }, async ({ page, browser }) => {
  test.slow();
  const { unit, manager, sara, omar, visitor } = await assignedLead(page);
  const desk = await signInFromAbroad(browser, manager.email);
  const lead = await findLead(desk, visitor.name);
  await assignLead(desk, lead, sara.id);

  await desk.goto(`/leads/${lead}`);
  await desk.getByRole("button", { name: "Schedule viewing" }).click();
  const dialog = desk.getByRole("dialog");
  await expect(dialog.getByLabel("Shown by")).toHaveValue(sara.id); // Suggested, because the request is hers.
  await expectNoBarriers(desk, "planning a viewing");
  await dialog.getByRole("button", { name: "Schedule viewing" }).click();
  await expect(dialog.getByText("This field is required.")).toBeVisible();
  await dialog.getByLabel("Date and time in Egypt").fill("2020-01-01T10:00");
  await dialog.getByRole("button", { name: "Schedule viewing" }).click();
  await expect(dialog.getByRole("alert")).toContainText("Choose a time that is still to come.");
  await dialog.getByLabel("Date and time in Egypt").fill("2099-01-05T10:00");
  await dialog.getByRole("button", { name: "Schedule viewing" }).click();
  await expect(dialog).toHaveCount(0);
  await expect(desk.getByRole("button", { name: "Schedule viewing" })).toHaveCount(0);
  await expect(desk.getByRole("main").getByRole("link", { name: "5 Jan 2099, 10:00" })).toBeVisible();

  const hers = await signInAs(browser, sara.email);
  await hers.getByRole("link", { name: "My viewings" }).click();
  await expect(hers.getByText("No viewings this day.")).toHaveCount(7);
  await hers.getByLabel("Go to date").fill("2099-01-07");
  const monday = hers.locator(".viewing-day", { hasText: "Monday" });
  await expect(hers.locator(".viewing-day h2").first()).toHaveText("Saturday 3 January");
  await expect(monday).toContainText("10:00");
  await expect(monday).toContainText(unit.code);
  await monday.getByRole("link", { name: visitor.name }).click();
  await expect(hers.getByRole("link", { name: international(visitor.phone) })).toBeVisible();
  await expect(hers.getByRole("button", { name: "Record outcome" })).toHaveCount(0);
  await hers.getByRole("button", { name: "Reschedule" }).click();
  await expect(hers.getByLabel("Date and time in Egypt")).toHaveValue("2099-01-05T10:00");
  await expect(hers.getByRole("dialog").getByLabel("Shown by")).toHaveCount(0);
  await hers.getByLabel("Date and time in Egypt").fill("2099-07-06T16:30"); // Summer, when the clock is an hour ahead.
  await hers.getByRole("dialog").getByRole("button", { name: "Reschedule" }).click();
  await expect(hers.getByRole("dialog")).toHaveCount(0);
  await expect(hers.getByText("16:30")).toBeVisible();

  const his = await signInAs(browser, omar.email);
  await his.goto(hers.url());
  await expect(his.getByRole("main").getByRole("alert")).toBeVisible();

  await desk.goto("/viewings?day=2099-07-06");
  await expect(desk.locator(".viewing-entry")).toContainText("16:30");
  await desk.getByLabel("Employee").selectOption({ label: sara.fullName });
  await desk.getByRole("button", { name: "Next week" }).click();
  await expect(desk.locator(".viewing-entry")).toHaveCount(0);
  await expect(desk.getByLabel("Employee")).toHaveValue(sara.id);
  await desk.getByRole("button", { name: "Previous week" }).click();
  await desk.locator(".viewing-entry").getByRole("link").click();
  await expectNoBarriers(desk, "/viewings/{id}");
  await desk.getByRole("button", { name: "Cancel viewing" }).click();
  await desk.getByRole("dialog").getByRole("button", { name: "Cancel viewing" }).click();
  await expect(desk.locator(".badge", { hasText: "Cancelled" })).toBeVisible();
  await expect(desk.getByRole("button", { name: "Reschedule" })).toHaveCount(0);

  const next = await beginViewing(hers, lead);
  await hers.goto(`/my-viewings/${next}`);
  await expect(hers.locator(".badge", { hasText: "Outcome missing" })).toBeVisible();
  await hers.getByRole("button", { name: "Record outcome" }).click();
  await hers.getByLabel("Outcome *").selectOption({ label: "Not suitable" });
  await hers.getByRole("dialog").getByRole("button", { name: "Record outcome" }).click();
  await expect(hers.locator(".badge", { hasText: "Not suitable" })).toBeVisible();
  await expect(hers.getByRole("main").getByRole("button")).toHaveCount(0);
});

for (const width of [1280, 360])
  test(`the calendar reads well in Arabic at ${width} px`, { tag: "@own-server" }, async ({ page, browser }) => {
    const { manager, sara, visitor } = await assignedLead(page);
    const context = await browser.newContext({ baseURL: stack.dashboardUrl, viewport: { width, height: 800 } });
    await useLanguage(context, "ar");
    const desk = await context.newPage();
    await signIn(desk, "ar", { email: manager.email, password });
    const lead = await findLead(desk, visitor.name);
    const viewing = await create(desk, `leads/${lead}/viewings`, { startsAt: "2099-01-05T10:00:00+02:00", employeeId: sara.id });
    for (const path of ["/viewings?day=2099-01-05", `/viewings/${viewing}`, `/leads/${lead}`]) {
      await desk.goto(path);
      await expect(desk.getByText("مؤكدة").first()).toBeVisible();
      await expectNoBarriers(desk, path);
      await expectToFit(desk, path);
      await desk.screenshot({ path: test.info().outputPath(`${path.split("/")[1]!.split("?")[0]}-${path.length}.png`), fullPage: true });
    }
  });
