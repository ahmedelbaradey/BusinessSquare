import { expect, test, type Page } from "@playwright/test";
import { expectNoBarriers } from "./barriers";
import { newCompany, newUser, signInAs } from "./people";
import { signIn, unique } from "./session";
import { changeUnit, newFloor, publishUnit, visit } from "./website";

const send = (visitor: Page) => visitor.getByRole("button", { name: "Send request" }).click();
const phone = () => `010${String(Math.floor(Math.random() * 1e8)).padStart(8, "0")}`;

test("a visitor asks for a viewing, and it reaches the right sales employee", async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const city = unique("City");
  const floor = await newFloor(page, company.id, city);
  const [small, large] = [await publishUnit(page, floor, 55), await publishUnit(page, floor, 400)];
  const [manager, sara, omar] = [await newUser(page, { places: { [company.id]: ["LeasingManager"] } }), await newUser(page, { places: { [company.id]: ["Sales"] } }), await newUser(page, { places: { [company.id]: ["Sales"] } })];

  const visitor = await visit(browser);
  await visitor.goto("/?utm_source=meta&utm_campaign=autumn");
  await expect(visitor).toHaveURL(/\/ar\/spaces/);
  await expect(visitor.locator("html")).toHaveAttribute("dir", "rtl");
  await visitor.getByRole("link", { name: "English" }).click();
  await expect(visitor.getByRole("heading", { level: 1, name: "Find a space" })).toBeVisible();
  await visitor.getByLabel("City").selectOption(city);
  await expect(visitor.getByRole("status")).toHaveText("Spaces found: 2");
  await expect(visitor.getByRole("heading", { level: 2 })).toHaveText(["Large spaces", "Small private offices"]);
  await expect(visitor.locator(".space-card h3")).toHaveText([`Private office ${large.code}`, `Private office ${small.code}`]);
  await visitor.getByLabel("Area").selectOption({ label: "Under 100 m²" });
  await expect(visitor.locator(".space-card")).toHaveCount(1);
  await visitor.getByRole("link", { name: "Remove filter: Under 100 m²" }).click();
  await expect(visitor.locator(".space-card")).toHaveCount(2);

  await visitor.getByRole("link", { name: small.code }).click();
  await expect(visitor.getByRole("heading", { level: 1, name: small.code })).toBeVisible();
  await expect(visitor.getByRole("main").getByText("Price on request").first()).toBeVisible();
  await visitor.locator(".gallery img").first().evaluate((x: HTMLImageElement) => x.decode()); // Fails when it is not a picture.
  await expect(visitor.getByRole("heading", { name: "Similar offices" })).toBeVisible();
  await expect(visitor.locator(".space-card").first()).toContainText(large.code);

  await visitor.getByRole("link", { name: "Request a viewing" }).click();
  await send(visitor);
  await expect(visitor.getByText("Check the marked fields. Nothing you typed was lost.")).toBeVisible();
  await expect(visitor.getByLabel("Name")).toBeFocused();
  const name = unique("Mona");
  await visitor.getByLabel("Name").fill(name);
  await visitor.getByLabel("Phone", { exact: false }).first().fill("12");
  await visitor.getByLabel("Notes, optional").fill("Near the metro");
  await send(visitor);
  await expect(visitor.getByRole("textbox", { name: "Phone" })).toBeFocused();
  await expect(visitor.getByLabel("Notes, optional")).toHaveValue("Near the metro");
  const number = phone();
  await visitor.getByRole("textbox", { name: "Phone" }).fill(number);
  await send(visitor);
  await expect(visitor.getByRole("heading", { name: "Request received" })).toBeFocused();
  const reference = (await visitor.locator(".received strong").textContent())!;
  expect(reference).toMatch(/^BS-/);

  const desk = await signInAs(browser, manager.email);
  await desk.getByRole("link", { name: "Leads" }).click();
  await desk.getByLabel("Search").fill(reference);
  const row = desk.getByRole("row", { name });
  await expect(row).toContainText(small.code);
  await expect(row).toContainText("Campaign: autumn");
  await expect(row).toContainText("Not assigned");
  await row.getByRole("link", { name }).click();
  await expect(desk.locator(".badge", { hasText: "Synced" })).toBeVisible();
  await expect(desk.getByText("Near the metro")).toBeVisible();
  await expectNoBarriers(desk, "/leads/{id}");
  await desk.getByRole("button", { name: "Assign lead" }).click();
  const dialog = desk.getByRole("dialog");
  await dialog.getByLabel("Employee").selectOption({ label: sara.fullName });
  await dialog.getByRole("button", { name: "Assign lead" }).click();
  await expect(dialog).toHaveCount(0);
  await expect(desk.getByRole("main").getByText(sara.fullName, { exact: true })).toBeVisible();

  const hers = await signInAs(browser, sara.email);
  await expect(hers).toHaveURL(/my-leads/);
  await hers.getByRole("link", { name }).click();
  await expect(hers.getByRole("link", { name: `+20${number.slice(1)}` })).toBeVisible();
  await expect(hers.getByRole("main").getByRole("button")).toHaveText(["Schedule viewing"]);
  const his = await signInAs(browser, omar.email);
  await expect(his.getByText("Nothing found")).toBeVisible();
  await his.goto(hers.url());
  await expect(his.getByRole("main").getByRole("alert")).toBeVisible();
});

test("an office is taken while a visitor looks at it", async ({ page, browser }) => {
  await signIn(page);
  const floor = await newFloor(page, (await newCompany(page)).id, unique("City"));
  const [unit, other] = [await publishUnit(page, floor, 40), await publishUnit(page, floor, 42)];
  const visitor = await visit(browser);
  await visitor.goto(`/en/spaces/${unit.id}/viewing`);
  await visitor.getByLabel("Name").fill("Hany");
  await visitor.getByRole("textbox", { name: "Phone" }).fill(phone());
  await changeUnit(page, unit.id, "commercial-status", "Reserved");
  await send(visitor);
  await expect(visitor.locator("form [role=alert]")).toContainText("no longer available");
  await expect(visitor.getByLabel("Name")).toHaveValue("Hany");

  await visitor.reload();
  await expect(visitor.getByRole("heading", { level: 1 })).toHaveText("This office is no longer available.");
  await expect(visitor.locator(".space-card").first()).toContainText(other.code);
  await visitor.goto("/en/nothing-here");
  await expect(visitor.getByRole("heading", { name: "Page not found" })).toBeVisible();
});

test("a lost connection loses neither the answers nor the request", async ({ page, browser }) => {
  await signIn(page);
  const unit = await publishUnit(page, await newFloor(page, (await newCompany(page)).id, unique("City")), 60);
  const visitor = await visit(browser);
  // The campaign in the link is damaged. That is no reason to refuse the visitor.
  await visitor.goto(`/en/spaces/${unit.id}/viewing?utm_source=meta&utm_campaign=au%01tumn${"%F0%9F%98%80".repeat(120)}`);
  const name = unique("Laila");
  await visitor.getByLabel("Name").fill(name);
  await visitor.getByRole("textbox", { name: "Phone" }).fill(phone());

  // The request arrives, but the answer gets lost on the way back.
  await visitor.route("**/api/v1/public/viewing-requests", async (route) => {
    await route.fetch();
    await route.abort();
  });
  await send(visitor);
  await expect(visitor.getByText("Check your connection and try again.")).toBeVisible();
  await expect(visitor.getByLabel("Name")).toHaveValue(name);
  await visitor.unrouteAll();
  await send(visitor);
  await expect(visitor.getByRole("heading", { name: "Request received" })).toBeVisible();
  const found = await page.request.get(`/api/v1/leads?search=${name}`);
  const { totalCount, items } = (await found.json()).data;
  expect([totalCount, items[0].campaign.slice(0, 6)]).toEqual([1, "autumn"]);
});

for (const language of ["en", "ar"] as const)
  for (const width of [1280, 360])
    test(`the website is open to everyone: ${language}, ${width} px`, async ({ page, browser }) => {
      await signIn(page);
      const city = unique("City");
      const floor = await newFloor(page, (await newCompany(page)).id, city);
      const [unit, taken] = [await publishUnit(page, floor, 70), await publishUnit(page, floor, 300)];
      await changeUnit(page, taken.id, "commercial-status", "Reserved");
      const visitor = await visit(browser);
      await visitor.setViewportSize({ width, height: 800 });
      for (const path of [`/spaces?city=${city}`, "/spaces?city=Nowhere", `/spaces/${unit.id}`, `/spaces/${taken.id}`, `/spaces/${unit.id}/viewing`, "/nothing-here"]) {
        await visitor.goto(`/${language}${path}`);
        await expectNoBarriers(visitor, path);
        expect(await visitor.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth), `${path} is wider than the screen`).toBe(0);
      }
      await visitor.goto(`/${language}/spaces/${unit.id}/viewing`);
      await visitor.locator("form button[type=submit]").click();
      await expect(visitor.locator("[aria-invalid=true]")).toHaveCount(2);
      await expectNoBarriers(visitor, "the form with mistakes");
    });
