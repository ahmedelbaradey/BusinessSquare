import { expect, test } from "../support/test";
import { newCompany } from "../support/people";
import { newProperty, publishUnit } from "../support/portfolio";
import { signIn, unique } from "../support/session";
import { stack } from "../support/stack";
import { visit } from "../support/visitors";

/** Larger than what any test made before, because the homepage has room for a few only. */
const enormous = () => 50_000 + (Math.floor(Date.now() / 1000) % 900_000);

test("the homepage shows the largest spaces first and starts a search", async ({ page, browser }) => {
  await signIn(page);
  const city = unique("City");
  const { floor, nameEn } = await newProperty(page, (await newCompany(page)).id, { city });
  const area = enormous();
  const [second, first] = [await publishUnit(page, floor, area), await publishUnit(page, floor, area + 0.5, { deliveryLevels: ["CoreAndShell", "Furnished"] })];
  const office = await publishUnit(page, floor, 499.99);

  const visitor = await visit(browser);
  await visitor.goto("/en");
  await expect(visitor.getByRole("heading", { level: 1 })).toHaveText("Office space sized to your company, in prime locations");
  await expect(visitor.getByText("We Operate Growth")).toBeVisible();
  const mine = visitor.locator(".space-row", { hasText: nameEn });
  await expect(mine.locator("h3")).toHaveText([`Private office ${first.code}`, `Private office ${second.code}`]);
  await expect(mine.first()).toContainText(`${(area + 0.5).toLocaleString("en")} m²`);
  await expect(mine.first()).toContainText("Core & Shell, Furnished");
  await expect(visitor.locator(".space-row", { hasText: office.code })).toHaveCount(0);
  await expect(visitor.getByRole("heading", { name: "Smaller offices and spaces" })).toBeVisible();

  const search = visitor.getByRole("search");
  await search.getByLabel("City").selectOption(city);
  await search.getByLabel("Area").selectOption({ label: "More than 1,000 m²" });
  await search.getByLabel("Delivery level").selectOption({ label: "Furnished" });
  await search.getByRole("button", { name: "Find a space" }).click();
  await expect(visitor).toHaveURL(new RegExp(`/en/spaces\\?.*city=${city}`));
  await expect(visitor.locator(".space-card h3")).toHaveText([`Private office ${first.code}`]);
  await expect(visitor.getByLabel("Delivery level")).toHaveValue("Furnished");

  await visitor.goto("/en");
  await visitor.getByRole("link", { name: first.code }).click();
  await expect(visitor.getByRole("heading", { level: 1, name: first.code })).toBeVisible();
  await visitor.getByRole("link", { name: "Business Square" }).click();
  await expect(visitor.getByText("We Operate Growth")).toBeVisible();
});

test("the search on the homepage needs no script", async ({ page, browser }) => {
  await signIn(page);
  const city = unique("City");
  const { floor } = await newProperty(page, (await newCompany(page)).id, { city });
  const office = await publishUnit(page, floor, 80);
  const visitor = await (await browser.newContext({ baseURL: stack.websiteUrl, javaScriptEnabled: false })).newPage();
  await visitor.goto("/en");
  await visitor.getByLabel("City").selectOption(city);
  await visitor.getByRole("button", { name: "Find a space" }).click();
  await expect(visitor.locator(".space-card h3")).toHaveText([`Private office ${office.code}`]);
});

for (const [asked, given] of [["en-GB,en;q=0.9,ar;q=0.8", "en"], ["ar-EG,ar;q=0.9,en;q=0.8", "ar"], ["fr-FR,fr;q=0.9", "ar"]] as const)
  test(`a first visit opens in the language of the browser: ${asked}`, async ({ request }) => {
    const answer = await request.get(`${stack.websiteUrl}/?utm_source=meta`, { headers: { "accept-language": asked }, maxRedirects: 0 });
    expect([answer.status(), answer.headers().location]).toEqual([307, `/${given}?utm_source=meta`]);
  });
