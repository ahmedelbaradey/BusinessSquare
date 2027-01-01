import type { Page } from "@playwright/test";

/** Collects what a person would not see but a developer should: script errors, refused requests, and anything loaded from elsewhere. */
export function watchForTrouble(page: Page, home: string) {
  const trouble: string[] = [];
  page.on("pageerror", (x) => trouble.push(`script error: ${x.message}`));
  page.on("console", (x) => x.type() === "error" && trouble.push(`console: ${x.text()} ${x.location().url}`));
  page.on("response", (x) => x.status() >= 400 && trouble.push(`${x.status()} ${x.request().method()} ${x.url()}`));
  page.on("request", (x) => /^https?:/.test(x.url()) && !x.url().startsWith(home) && trouble.push(`loaded from elsewhere: ${x.url()}`));
  return trouble;
}
