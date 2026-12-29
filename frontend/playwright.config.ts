import { defineConfig, devices } from "@playwright/test";
import { stack } from "./e2e/stack";

/** Runs the real API and production builds of the portal and the website against a database that exists only for this run. */
export default defineConfig({
  testDir: "./e2e",
  timeout: 120_000, // The longest journeys need about a minute on a busy computer.
  expect: { timeout: 15_000 }, // Pages load slowly while three browsers share a busy computer.
  fullyParallel: true,
  workers: process.env.CI ? 2 : 3,
  reporter: "list",
  globalTeardown: "./e2e/drop-database.ts",
  use: { baseURL: stack.portalUrl, trace: "retain-on-failure", screenshot: "only-on-failure" },
  projects: [{ name: "edge", use: { ...devices["Desktop Edge"], channel: process.env.E2E_BROWSER ?? "msedge" } }],
  webServer: [
    { command: `dotnet "${stack.apiDll}"`, url: `${stack.apiUrl}/health/ready`, env: stack.apiEnvironment, timeout: 60_000 },
    {
      command: `pnpm --filter @bs/admin-dashboard exec next start -p ${stack.portalPort}`,
      url: `${stack.portalUrl}/sign-in`,
      env: { API_BASE_URL: stack.apiUrl, INSECURE_COOKIES: "true" },
      timeout: 60_000,
    },
    {
      command: `pnpm --filter @bs/public-website exec next start -p ${stack.websitePort}`,
      url: `${stack.websiteUrl}/brand/symbol-red.svg`,
      env: { API_BASE_URL: stack.apiUrl },
      timeout: 60_000,
    },
  ],
});
