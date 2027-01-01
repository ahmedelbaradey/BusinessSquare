import { expect, test, type Page } from "../support/test";
import { expectNoBarriers } from "../support/barriers";
import { newCompany, newUser } from "../support/people";
import { newProperty, publishUnit, setStatus } from "../support/portfolio";
import { read, signIn, signInAs, unique } from "../support/session";
import { international, newPhone, visit } from "../support/visitors";

const send = (visitor: Page) => visitor.getByRole("button", { name: "Send request" }).click();

test("a visitor asks for a viewing, and it reaches the right sales employee", { tag: "@own-server" }, async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const city = unique("City");
  const { floor } = await newProperty(page, company.id, { city });
  const [small, large] = [await publishUnit(page, floor, 55), await publishUnit(page, floor, 600)];
  const hire = (role: string) => newUser(page, { places: { [company.id]: [role] } });
  const [manager, sara, omar] = [await hire("LeasingManager"), await hire("Sales"), await hire("Sales")];

  const visitor = await visit(browser);
  await visitor.goto("/?utm_source=meta&utm_campaign=autumn");
  await expect(visitor).toHaveURL(/\/en\?utm_source/);
  await visitor.getByRole("navigation", { name: "Main" }).getByRole("link", { name: "Find a space" }).click();
  await expect(visitor.getByRole("heading", { level: 1, name: "Find a space" })).toBeVisible();
  await visitor.getByLabel("City").selectOption(city);
  await expect(visitor.getByRole("status")).toHaveText("Spaces found: 2");
  await expect(visitor.getByRole("heading", { level: 2 })).toHaveText(["Large spaces", "Smaller offices and spaces", "Not listed here?"]);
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
  const number = newPhone();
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
  await expect(hers.getByRole("link", { name: international(number) })).toBeVisible();
  await expect(hers.getByRole("main").getByRole("button")).toHaveText(["Schedule viewing"]);
  const his = await signInAs(browser, omar.email);
  await expect(his.getByText("Nothing found")).toBeVisible();
  await his.goto(hers.url());
  await expect(his.getByRole("main").getByRole("alert")).toBeVisible();
});

test("an office is taken while a visitor looks at it", { tag: "@own-server" }, async ({ page, browser }) => {
  await signIn(page);
  const { floor } = await newProperty(page, (await newCompany(page)).id);
  const [unit, other] = [await publishUnit(page, floor, 40), await publishUnit(page, floor, 42)];
  const visitor = await visit(browser);
  await visitor.goto(`/en/spaces/${unit.id}/viewing`);
  await visitor.getByLabel("Name").fill("Hany");
  await visitor.getByRole("textbox", { name: "Phone" }).fill(newPhone());
  await setStatus(page, unit.id, "commercial-status", "Reserved");
  await send(visitor);
  await expect(visitor.locator("form [role=alert]")).toContainText("no longer available");
  await expect(visitor.getByLabel("Name")).toHaveValue("Hany");

  await visitor.reload();
  await expect(visitor.getByRole("heading", { level: 1 })).toHaveText("This office is no longer available.");
  await expect(visitor.locator(".space-card").first()).toContainText(other.code);
  await visitor.goto("/en/nothing-here");
  await expect(visitor.getByRole("heading", { name: "Page not found" })).toBeVisible();
});

test("a lost connection loses neither the answers nor the request", { tag: "@own-server" }, async ({ page, browser }) => {
  await signIn(page);
  const unit = await publishUnit(page, (await newProperty(page, (await newCompany(page)).id)).floor, 60);
  const visitor = await visit(browser);
  // The campaign in the link is damaged. That is no reason to refuse the visitor.
  await visitor.goto(`/en/spaces/${unit.id}/viewing?utm_source=meta&utm_campaign=au%01tumn${"%F0%9F%98%80".repeat(120)}`);
  const name = unique("Laila");
  await visitor.getByLabel("Name").fill(name);
  await visitor.getByRole("textbox", { name: "Phone" }).fill(newPhone());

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
  const { totalCount, items } = await read(page, `leads?search=${name}`);
  expect([totalCount, items[0].campaign.slice(0, 6)]).toEqual([1, "autumn"]);
});
