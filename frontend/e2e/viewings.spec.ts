import { expect, test, type Browser, type Page } from "@playwright/test";
import { expectNoBarriers } from "./barriers";
import { newCompany, newUser, signInAs } from "./people";
import { create, signIn, unique, useLanguage } from "./session";
import { stack } from "./stack";
import { newFloor, publishUnit } from "./website";

/** A visitor's request that already belongs to a sales employee, and the people around it. */
async function assignedLead(page: Page) {
  await signIn(page);
  const company = await newCompany(page);
  const unit = await publishUnit(page, await newFloor(page, company.id, unique("City")), 55);
  const hire = (role: string) => newUser(page, { places: { [company.id]: [role] } });
  const [manager, sara, omar] = [await hire("LeasingManager"), await hire("Sales"), await hire("Sales")];
  const visitor = { name: unique("Mona"), phone: `010${String(Math.floor(Math.random() * 1e8)).padStart(8, "0")}` };
  const sent = await page.request.post(`${stack.apiUrl}/api/v1/public/viewing-requests`, {
    data: { submissionId: crypto.randomUUID(), unitId: unit.id, ...visitor, contactBy: "PhoneCall", language: "ar" },
  });
  expect(sent.status(), await sent.text()).toBe(201);
  return { unit, manager, sara, omar, visitor };
}

async function assign(desk: Page, name: string, employeeId: string) {
  const lead = (await (await desk.request.get(`/api/v1/leads?search=${name}`)).json()).data.items[0].id;
  const { version } = (await (await desk.request.get(`/api/v1/leads/${lead}`)).json()).data;
  const answer = await desk.request.put(`/api/v1/leads/${lead}/employee`, { data: { employeeId, version }, headers: { origin: stack.portalUrl } });
  expect(answer.status(), await answer.text()).toBe(200);
  await expect.poll(async () => (await (await desk.request.get(`/api/v1/leads/${lead}`)).json()).data.employeeId).toBe(employeeId);
  return lead as string;
}

/** Signs in on a computer whose clock is set to New York, to see that times stay Egyptian. */
async function signInFromAbroad(browser: Browser, email: string) {
  const page = await (await browser.newContext({ baseURL: stack.portalUrl, timezoneId: "America/New_York" })).newPage();
  await signIn(page, "en", { email, password: "First-Passw0rd" });
  return page;
}

test("a viewing is planned, moved and done", async ({ page, browser }) => {
  test.slow();
  const { unit, manager, sara, omar, visitor } = await assignedLead(page);
  const desk = await signInFromAbroad(browser, manager.email);
  const lead = await assign(desk, visitor.name, sara.id);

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
  await expect(hers.getByRole("link", { name: `+20${visitor.phone.slice(1)}` })).toBeVisible();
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

  // The next one begins right away, so that its outcome can be recorded.
  const next = await create(hers, `my-leads/${lead}/viewings`, { startsAt: new Date(Date.now() + 2000).toISOString() });
  await hers.waitForTimeout(2500);
  await hers.goto(`/my-viewings/${next}`);
  await expect(hers.locator(".badge", { hasText: "Outcome missing" })).toBeVisible();
  await hers.getByRole("button", { name: "Record outcome" }).click();
  await hers.getByLabel("Outcome *").selectOption({ label: "Not suitable" });
  await hers.getByRole("dialog").getByRole("button", { name: "Record outcome" }).click();
  await expect(hers.locator(".badge", { hasText: "Not suitable" })).toBeVisible();
  await expect(hers.getByRole("main").getByRole("button")).toHaveCount(0);
});

for (const width of [1280, 360])
  test(`the calendar reads well in Arabic at ${width} px`, async ({ page, browser }) => {
    const { manager, sara, visitor } = await assignedLead(page);
    const context = await browser.newContext({ baseURL: stack.portalUrl, viewport: { width, height: 800 } });
    await useLanguage(context, "ar");
    const desk = await context.newPage();
    await signIn(desk, "ar", { email: manager.email, password: "First-Passw0rd" });
    const lead = (await (await desk.request.get(`/api/v1/leads?search=${visitor.name}`)).json()).data.items[0].id;
    const viewing = await create(desk, `leads/${lead}/viewings`, { startsAt: "2099-01-05T10:00:00+02:00", employeeId: sara.id });
    for (const path of ["/viewings?day=2099-01-05", `/viewings/${viewing}`, `/leads/${lead}`]) {
      await desk.goto(path);
      await expect(desk.getByText("مؤكدة").first()).toBeVisible();
      await expectNoBarriers(desk, path);
      expect(await desk.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth), `${path} is wider than the screen`).toBe(0);
      await desk.screenshot({ path: test.info().outputPath(`${path.split("/")[1]!.split("?")[0]}-${path.length}.png`), fullPage: true });
    }
  });
