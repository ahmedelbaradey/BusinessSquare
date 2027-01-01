import { randomBytes } from "node:crypto";
import { readFileSync } from "node:fs";
import path from "node:path";

const host = path.resolve(__dirname, "../../../src/Hosts/BusinessSquare.Api");

/** From the environment in CI, otherwise from this machine's development settings. */
function serverConnection(): string {
  const fromEnvironment = process.env.ConnectionStrings__Default;
  if (fromEnvironment) return fromEnvironment;
  const file = readFileSync(path.join(host, "appsettings.Development.local.json"), "utf8");
  return JSON.parse(file.replace(/^\uFEFF/, "")).ConnectionStrings.Default;
}

function required(name: string): string {
  const value = process.env[name];
  if (!value) throw new Error(`${name} is needed together with E2E_DASHBOARD_URL.`);
  return value;
}

// Playwright's workers load this file again; the first process decides and the rest inherit.
process.env.E2E_DATABASE ??= `businesssquare_e2e_${Date.now()}`;
process.env.E2E_PASSWORD ??= `${randomBytes(12).toString("hex")}-Aa1!`;

const ports = { api: 5190, dashboard: 3190, website: 3290, cutOffWebsite: 3291 };
const local = (port: number) => `http://localhost:${port}`;
const database = process.env.E2E_DATABASE;

/** Set when the tests run against servers that are already running somewhere, instead of starting their own. */
const given = process.env.E2E_DASHBOARD_URL?.replace(/\/$/, "");

const admin = given
  ? { email: required("E2E_ADMIN_EMAIL"), password: required("E2E_ADMIN_PASSWORD") }
  : { email: "admin@e2e.local", password: process.env.E2E_PASSWORD };

export const stack = {
  isGiven: given !== undefined,
  ports,
  database,
  admin,
  dashboardUrl: given ?? local(ports.dashboard),
  websiteUrl: given ? required("E2E_WEBSITE_URL").replace(/\/$/, "") : local(ports.website),
  /** A second website whose API does not answer. */
  cutOffWebsiteUrl: local(ports.cutOffWebsite),
  apiUrl: local(ports.api),
  apiDll: path.join(host, "bin/Debug/net10.0/BusinessSquare.Api.dll"),
  uploads: path.join(process.env.TEMP ?? "/tmp", database),
  apiEnvironment: () => ({
    ASPNETCORE_ENVIRONMENT: "E2E",
    ASPNETCORE_URLS: local(ports.api),
    ConnectionStrings__Default: serverConnection().replace(/Database=[^;]+/i, `Database=${database}`),
    Database__MigrateOnStartup: "true",
    Jwt__Secret: randomBytes(48).toString("base64"),
    AdminSeed__Email: admin.email,
    AdminSeed__Password: admin.password,
    RateLimits__AuthPerMinute: "1000",
    RateLimits__VisitorRequestsPerMinute: "1000",
    Crm__Provider: "StandIn",
    Crm__CheckEverySeconds: "1",
    Storage__LocalPath: path.join(process.env.TEMP ?? "/tmp", database),
  }),
};
