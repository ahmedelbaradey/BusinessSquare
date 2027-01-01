import { expect, test, type Page } from "../support/test";
import { expectNoBarriers } from "../support/barriers";
import { read, signIn, unique } from "../support/session";
import { newPhone, visit } from "../support/visitors";

const send = (visitor: Page) => visitor.getByRole("button", { name: "Send request" }).click();

test("a company describes the space it needs, and the request reaches the leads", { tag: "@own-server" }, async ({ page, browser }) => {
  await signIn(page);
  const visitor = await visit(browser);
  await visitor.goto("/en?utm_source=meta&utm_campaign=towers");
  await visitor.getByRole("main").getByRole("link", { name: "Tell us what you need" }).first().click();
  await expect(visitor.getByRole("heading", { level: 1 })).toHaveText("Tell us what you need");
  await visitor.getByLabel("Area in m², optional").fill("1200");
  await visitor.getByLabel("Location, optional").fill("New Capital");
  await visitor.getByLabel("Number of employees, optional").fill("150");
  await visitor.getByLabel("Delivery level, optional").selectOption({ label: "Core & Shell" });
  await send(visitor);
  await expect(visitor.getByText("Check the marked fields. Nothing you typed was lost.")).toBeVisible();
  await expect(visitor.getByLabel("Name")).toBeFocused();
  await expect(visitor.getByLabel("Location, optional")).toHaveValue("New Capital");
  await expectNoBarriers(visitor, "the space request with mistakes");

  const name = unique("Hany");
  await visitor.getByLabel("Name").fill(name);
  await visitor.getByRole("textbox", { name: "Phone" }).fill(newPhone());
  await send(visitor);
  await expect(visitor.getByRole("heading", { name: "Request received" })).toBeFocused();
  const reference = (await visitor.locator(".received strong").textContent())!;
  expect(reference).toMatch(/^BS-/);

  await page.goto(`/leads?search=${reference}`);
  const row = page.getByRole("row", { name });
  await expect(row).toContainText("Any suitable space, 1,200 m², New Capital");
  await expect(row).toContainText("Campaign: towers");
  await row.getByRole("link", { name }).click();
  await expect(page.getByRole("main")).toContainText("Core & Shell");
  await expect(page.getByText("There is nothing to view yet.")).toBeVisible();
  await expect(page.getByRole("button", { name: "Schedule viewing" })).toHaveCount(0);
  await expectNoBarriers(page, "a lead without a unit");
});

test("name and phone are enough, and a second tap sends nothing twice", { tag: "@own-server" }, async ({ page, browser }) => {
  await signIn(page);
  const visitor = await visit(browser);
  await visitor.goto("/ar/space-request");
  const name = unique("Laila");
  await visitor.getByLabel("الاسم").fill(name);
  await visitor.getByRole("textbox", { name: "الهاتف" }).fill("٠١٠٢٣٤٥٦٧٨٩");
  await visitor.getByRole("button", { name: "أرسل الطلب" }).dblclick();
  await expect(visitor.getByRole("heading", { name: "استلمنا طلبك" })).toBeVisible();
  const { totalCount, items } = await read(page, `leads?search=${name}`);
  expect([totalCount, items[0].unitCode, items[0].city]).toEqual([1, null, null]);
});
