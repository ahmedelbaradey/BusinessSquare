import { expect, test } from "../support/test";
import { newCompany } from "../support/people";
import { addFile, floorPlan, newProperty, newUnit, publishUnit } from "../support/portfolio";
import { signIn, unique } from "../support/session";
import { stack } from "../support/stack";
import { visit } from "../support/visitors";

test("filters work together, live in the address and survive going back", async ({ page, browser }) => {
  await signIn(page);
  const city = unique("City");
  const { floor } = await newProperty(page, (await newCompany(page)).id, { city });
  const office = await publishUnit(page, floor, 100);
  const room = await publishUnit(page, floor, 99, { type: "MeetingRoom" });
  const large = await publishUnit(page, floor, 500, { type: "ServicedOffice", deliveryLevels: ["CoreAndShell", "Serviced"] });

  const visitor = await visit(browser);
  const cards = visitor.locator(".space-card h3");
  await visitor.goto("/en/spaces");
  await visitor.getByLabel("City").selectOption(city);
  await expect(cards).toHaveCount(3);
  await visitor.getByLabel("Space type").selectOption({ label: "Meeting room" });
  await expect(cards).toHaveText([`Meeting room ${room.code}`]);
  await visitor.getByLabel("Area").selectOption({ label: "500 to 1,000 m²" });
  await expect(visitor.getByText("No space matches these filters.")).toBeVisible();

  await visitor.goBack();
  await expect(cards).toHaveText([`Meeting room ${room.code}`]);
  await expect(visitor.getByLabel("Area")).toHaveValue("");
  await visitor.getByRole("link", { name: "Remove filter: Meeting room" }).click();
  for (const [area, found] of [["Under 100 m²", `Meeting room ${room.code}`], ["100 to 200 m²", `Private office ${office.code}`], ["500 to 1,000 m²", `Serviced office ${large.code}`]] as const) {
    await visitor.getByLabel("Area").selectOption({ label: area });
    await expect(cards).toHaveText([found]);
  }

  await visitor.getByLabel("Area").selectOption({ label: "Any size" });
  await visitor.getByLabel("Delivery level").selectOption({ label: "Serviced" }); // Found by one of its two levels.
  await expect(cards).toHaveText([`Serviced office ${large.code}`]);
  await expect(visitor.locator(".space-card")).toContainText("Core & Shell, Serviced");

  // Somebody opens the address they were sent, and prefers Arabic.
  const friend = await visit(browser);
  await friend.goto(visitor.url());
  await expect(friend.locator(".space-card")).toHaveCount(1);
  await friend.getByRole("link", { name: "العربية" }).click();
  await expect(friend).toHaveURL(/\/ar\/spaces\?.*level=/);
  await expect(friend.locator("html")).toHaveAttribute("lang", "ar");
  await expect(friend.locator(".space-card")).toContainText(large.code);

  await visitor.goto(`/en/spaces?city=${city}&type=Castle&area=7&level=Gold&page=-3`);
  await expect(cards).toHaveCount(3); // What the address gets wrong is ignored.
});

test("choosing quickly on a slow connection loses no choice", async ({ page, browser }) => {
  await signIn(page);
  const city = unique("City");
  const { floor } = await newProperty(page, (await newCompany(page)).id, { city });
  const [office, room] = [await publishUnit(page, floor, 120), await publishUnit(page, floor, 90, { type: "MeetingRoom" })];
  const visitor = await visit(browser);
  const cards = visitor.locator(".space-card h3");
  await visitor.goto("/en/spaces");
  await visitor.route("**/en/spaces?*", async (route) => {
    await new Promise((resolve) => setTimeout(resolve, 1000));
    await route.continue();
  });
  await visitor.getByLabel("City").selectOption(city);
  await visitor.getByLabel("Space type").selectOption({ label: "Meeting room" });
  await expect(visitor.getByLabel("City")).toHaveValue(city); // It does not jump back while the list loads.
  await expect(cards).toHaveText([`Meeting room ${room.code}`]);

  await visitor.getByRole("link", { name: "Remove filter: Meeting room" }).click();
  await visitor.getByLabel("Area").selectOption({ label: "100 to 200 m²" });
  await expect(cards).toHaveText([`Private office ${office.code}`]);
  await expect(visitor.getByLabel("City")).toHaveValue(city);
});

test("a long list comes in pages", async ({ page, browser }) => {
  await signIn(page);
  const city = unique("City");
  const { floor } = await newProperty(page, (await newCompany(page)).id, { city });
  for (let made = 0; made < 13; made += 5) await Promise.all(Array.from({ length: Math.min(5, 13 - made) }, (_, i) => publishUnit(page, floor, 20 + made + i)));

  const visitor = await visit(browser);
  await visitor.goto(`/en/spaces?city=${city}`);
  await expect(visitor.getByRole("status")).toHaveText("Spaces found: 13");
  await expect(visitor.locator(".space-card")).toHaveCount(12);
  const first = await visitor.locator(".space-card h3").allTextContents();
  await expect(visitor.getByRole("link", { name: "Previous" })).toHaveCount(0);
  await visitor.getByRole("link", { name: "Next" }).click();
  await expect(visitor.getByText("Page 2 of 2")).toBeVisible();
  await expect(visitor.locator(".space-card")).toHaveCount(1);
  expect(first).not.toContain(await visitor.locator(".space-card h3").textContent());
  await expect(visitor.getByRole("link", { name: "Next" })).toHaveCount(0);
  await visitor.getByLabel("Space type").selectOption({ label: "Private office" }); // A new choice starts at the first page.
  await expect(visitor.getByText("Page 1 of 2")).toBeVisible();
});

test("the page of an office tells what there is to know, in both languages", async ({ page, browser }) => {
  await signIn(page);
  const { floor, nameAr, nameEn } = await newProperty(page, (await newCompany(page)).id);
  const details = { nameAr: "مكتب النيل", nameEn: "Nile office", descriptionAr: "إطلالة على النيل", descriptionEn: "With a view of the Nile" };
  const office = await publishUnit(page, floor, 1250.5, details);
  await addFile(page, office.id, "FloorPlan", floorPlan);

  const visitor = await visit(browser);
  await visitor.goto(`/en/spaces/${office.id}`);
  await expect(visitor).toHaveTitle(`Nile office ${office.code} | Business Square`);
  const main = visitor.getByRole("main");
  for (const text of ["With a view of the Nile", "1,250.5 m²", "Fully finished", "No commission for tenants", "Main building", "Nile Corniche", nameEn]) await expect(main.getByText(text, { exact: false }).first()).toBeVisible();
  const plan = main.getByRole("link", { name: "Floor plan (opens in a new tab)" });
  const file = await visitor.request.get((await plan.getAttribute("href"))!);
  expect([file.status(), file.headers()["content-type"]]).toEqual([200, "application/pdf"]);

  await visitor.getByRole("link", { name: "العربية" }).click();
  await expect(visitor.getByRole("heading", { level: 1 })).toHaveText(`مكتب النيل ${office.code}`);
  for (const text of ["إطلالة على النيل", "المبنى الرئيسي", "كورنيش النيل", nameAr]) await expect(main.getByText(text, { exact: false }).first()).toBeVisible();
});

test("an office that is not on the website cannot be reached by guessing", async ({ page, browser }) => {
  await signIn(page);
  const { floor } = await newProperty(page, (await newCompany(page)).id);
  const hidden = await newUnit(page, floor);
  await addFile(page, hidden.id, "FloorPlan", floorPlan);
  const [file] = (await (await page.request.get(`/api/v1/units/${hidden.id}`)).json()).data.media;

  const visitor = await visit(browser);
  for (const id of [hidden.id, crypto.randomUUID(), "not-an-id"]) {
    await visitor.goto(`/en/spaces/${id}`);
    await expect(visitor.getByRole("heading", { level: 1 }), id).toHaveText("This office is no longer available.");
    await expect(visitor.getByText(hidden.code)).toHaveCount(0);
  }
  expect((await visitor.request.get(`/api/v1/public/units/${hidden.id}/media/${file.id}`)).status()).toBe(404);
  // The website passes on what is public, and nothing else.
  for (const path of ["units", `units/${hidden.id}`, "leads", "public/../units", "public/%2e%2e/units"])
    expect((await visitor.request.get(`${stack.websiteUrl}/api/v1/${path}`)).status(), path).toBe(404);
});
