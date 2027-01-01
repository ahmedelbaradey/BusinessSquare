import { test as base } from "@playwright/test";

export { expect, type Browser, type Page } from "@playwright/test";

/** Closes the windows of every visitor and employee after each test. Otherwise they pile up, and Safari becomes ten times slower. */
export const test = base.extend<{ closedWindows: void }>({
  closedWindows: [
    async ({ browser }, use) => {
      await use();
      await Promise.all(browser.contexts().map((x) => x.close()));
    },
    { auto: true },
  ],
});
