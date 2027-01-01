import { expect, test } from "@playwright/test";
import { newCompany } from "../support/people";
import { newProperty, publishUnit } from "../support/portfolio";
import { signIn, unique } from "../support/session";
import { newPhone, visit } from "../support/visitors";

test("a viewing is requested with the keyboard alone", { tag: "@own-server" }, async ({ page, browser, browserName, isMobile }) => {
  test.skip(isMobile, "Phones have no keyboard.");
  test.skip(browserName === "webkit", "Whether Tab stops at links is a setting of Safari, and off at first.");
  await signIn(page);
  const city = unique("City");
  const { floor } = await newProperty(page, (await newCompany(page)).id, { city });
  const office = await publishUnit(page, floor, 55);
  const visitor = await visit(browser);
  const focused = visitor.locator(":focus");

  /** Goes on with Tab until it reaches `name`, as somebody without a mouse would. */
  const tabTo = async (name: string | RegExp) => {
    for (let pressed = 0; pressed < 30; pressed += 1) {
      await visitor.keyboard.press("Tab");
      const label = await focused.evaluate((x) => (x as HTMLInputElement).labels?.[0]?.textContent ?? x.textContent ?? "").catch(() => "");
      if (typeof name === "string" ? label.includes(name) : name.test(label)) return;
    }
    throw new Error(`Tab never reached ${name}`);
  };

  await visitor.goto(`/en/spaces?city=${city}`);
  await visitor.keyboard.press("Tab");
  await expect(focused).toHaveText("Skip to the content");
  await visitor.keyboard.press("Enter");
  await expect(visitor.locator("#main")).toBeFocused();
  await tabTo(office.code);
  await visitor.keyboard.press("Enter");
  await expect(visitor.getByRole("heading", { level: 1, name: office.code })).toBeVisible();
  await tabTo("Request a viewing");
  await visitor.keyboard.press("Enter");
  await expect(visitor.getByLabel("Name")).toBeVisible();
  await tabTo(/^Name/);
  await visitor.keyboard.type("Mona");
  await tabTo(/^Phone/);
  await visitor.keyboard.type(newPhone());
  await visitor.keyboard.press("Enter");
  await expect(visitor.getByRole("heading", { name: "Request received" })).toBeFocused();
});
