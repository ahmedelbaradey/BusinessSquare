import { expect, test } from "../support/test";
import { expectNoBarriers, expectToFit } from "../support/barriers";
import { addressOf, pagesOf } from "../support/pages";
import { newCompany } from "../support/people";
import { newProperty, publishUnit, setStatus } from "../support/portfolio";
import { signIn, unique } from "../support/session";
import { stack } from "../support/stack";
import { watchForTrouble } from "../support/trouble";
import { visit } from "../support/visitors";

const missing = "/[...missing]";
const routes = pagesOf("public-website/src/app/[locale]").filter((x) => x !== missing);

/** Lists show the spaces of other tests too, and a photo goes the moment its space is taken. */
const isPhotoOfAnother = (trouble: string, unitId: string) => trouble.includes("404") && trouble.includes("%2Fmedia%2F") && !trouble.includes(unitId);

for (const language of ["en", "ar"] as const)
  for (const width of [1280, 360])
    test(`every page opens without errors or barriers, and fits: ${language}, ${width} px`, async ({ page, browser, isMobile }) => {
      test.skip(isMobile && width > 360, "A phone is never this wide.");
      test.slow();
      await signIn(page);
      const city = unique("City");
      const { floor } = await newProperty(page, (await newCompany(page)).id, { city });
      const [unit, taken] = [await publishUnit(page, floor, 70), await publishUnit(page, floor, 300)];
      await setStatus(page, taken.id, "commercial-status", "Reserved");

      const visitor = await visit(browser);
      await visitor.setViewportSize({ width, height: 800 });
      const trouble = watchForTrouble(visitor, stack.websiteUrl);
      const states = [`/spaces?city=${city}`, "/spaces?city=Nowhere", `/spaces/${taken.id}`];
      for (const path of [...routes.map((x) => addressOf(x, { spaces: unit.id })), ...states]) {
        await visitor.goto(`/${language}${path}`);
        await expect(visitor.locator("html")).toHaveAttribute("dir", language === "ar" ? "rtl" : "ltr");
        await expectNoBarriers(visitor, path);
        await expectToFit(visitor, path);
        expect(trouble.filter((x) => !isPhotoOfAnother(x, unit.id)), path).toEqual([]);
      }
      await visitor.goto(`/${language}/spaces/${unit.id}/viewing`);
      await visitor.locator("form button[type=submit]").click();
      await expect(visitor.locator("[aria-invalid=true]")).toHaveCount(2);
      await expectNoBarriers(visitor, "the form with mistakes");

      expect((await visitor.goto(`/${language}/nothing-here`))!.status()).toBe(404);
      await expectNoBarriers(visitor, "a page that does not exist");
      await expectToFit(visitor, "a page that does not exist");
    });

test("no other site can show the website inside its own", async ({ request }) => {
  const headers = (await request.get(`${stack.websiteUrl}/en/spaces`)).headers();
  expect(headers).toMatchObject({ "x-frame-options": "DENY", "x-content-type-options": "nosniff", "referrer-policy": "strict-origin-when-cross-origin" });
  expect(headers).not.toHaveProperty("x-powered-by");
});

test("when the API is away, visitors read so in their own language", { tag: "@own-server" }, async ({ browser }) => {
  const visitor = await (await browser.newContext({ baseURL: stack.cutOffWebsiteUrl })).newPage();
  for (const [language, title, retry] of [["en", "We could not load this page", "Try again"], ["ar", "تعذر تحميل الصفحة", "حاول مرة أخرى"]] as const) {
    await visitor.goto(`/${language}/spaces`);
    await expect(visitor.getByRole("heading", { level: 1 })).toHaveText(title);
    await visitor.getByRole("button", { name: retry }).click();
    await expect(visitor.getByRole("heading", { level: 1 })).toHaveText(title);
    await expect(visitor.getByRole("main")).not.toContainText(/localhost|fetch|digest/i);
  }
});
