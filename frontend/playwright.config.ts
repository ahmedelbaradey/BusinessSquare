import { defineConfig, devices, type PlaywrightTestConfig } from "@playwright/test";
import { stack } from "./e2e/support/stack";

const { ports } = stack;
const startTimeout = 180_000;
const website = "website/**/*.spec.ts";
const startWebsite = (port: number, apiUrl: string) => ({
  command: `pnpm --filter @bs/public-website exec next start -p ${port}`,
  url: `http://localhost:${port}/brand/symbol-red.svg`,
  env: { API_BASE_URL: apiUrl },
  timeout: startTimeout,
});

/** The real API and production builds of both web apps, with a database that exists only for this run. */
const ownServers = (): PlaywrightTestConfig["webServer"] => [
  { command: `dotnet "${stack.apiDll}"`, url: `${stack.apiUrl}/health/ready`, env: stack.apiEnvironment(), timeout: startTimeout },
  {
    command: `pnpm --filter @bs/admin-dashboard exec next start -p ${ports.dashboard}`,
    url: `${stack.dashboardUrl}/sign-in`,
    env: { API_BASE_URL: stack.apiUrl, INSECURE_COOKIES: "true" },
    timeout: startTimeout,
  },
  startWebsite(ports.website, stack.apiUrl),
  startWebsite(ports.cutOffWebsite, "http://localhost:9"), // Nothing listens there.
];

/** Chrome is already on GitHub's computers, and Edge on Windows. */
const chromium = { channel: process.env.E2E_BROWSER ?? "msedge" };

export default defineConfig({
  testDir: "./e2e",
  timeout: stack.isGiven ? 600_000 : 180_000, // The longest journeys need about a minute on a busy computer, and Safari two.
  expect: { timeout: 15_000 }, // Pages load slowly while three browsers share a busy computer.
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  workers: stack.isGiven ? 1 : process.env.CI ? 2 : 3,
  reporter: process.env.CI ? [["list"], ["github"], ["blob"]] : [["list"], ["html", { open: "never" }]],
  grepInvert: stack.isGiven ? /@own-server/ : undefined,
  globalTeardown: stack.isGiven ? undefined : "./e2e/support/drop-database.ts",
  use: { baseURL: stack.dashboardUrl, trace: "retain-on-failure", screenshot: "only-on-failure" },
  // Employees work on a computer. Visitors come with anything, so the website is tested on everything.
  projects: [
    { name: "desktop", use: { ...devices["Desktop Chrome"], ...chromium } },
    { name: "firefox", use: devices["Desktop Firefox"], testMatch: website },
    { name: "safari", use: devices["Desktop Safari"], testMatch: website },
    { name: "android", use: { ...devices["Pixel 7"], ...chromium }, testMatch: website },
    { name: "iphone", use: devices["iPhone 15"], testMatch: website },
  ],
  webServer: stack.isGiven ? undefined : ownServers(),
});
