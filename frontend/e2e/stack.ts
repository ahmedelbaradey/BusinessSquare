import { randomBytes } from "node:crypto";
import { readFileSync } from "node:fs";
import path from "node:path";

const host = path.resolve(__dirname, "../../src/Hosts/BusinessSquare.Api");

/** From the environment in CI, otherwise from this machine's development settings. */
function serverConnection(): string {
  const fromEnvironment = process.env.ConnectionStrings__Default;
  if (fromEnvironment) return fromEnvironment;
  const file = readFileSync(path.join(host, "appsettings.Development.local.json"), "utf8");
  return JSON.parse(file.replace(/^\uFEFF/, "")).ConnectionStrings.Default;
}

// Playwright's workers load this file again; the first process decides and the rest inherit.
process.env.E2E_DATABASE ??= `businesssquare_e2e_${Date.now()}`;
process.env.E2E_PASSWORD ??= `${randomBytes(12).toString("hex")}-Aa1!`;

const apiPort = 5190;
const portalPort = 3190;
const websitePort = 3290;
const adminEmail = "admin@e2e.local";
const adminPassword = process.env.E2E_PASSWORD;
const database = process.env.E2E_DATABASE;

export const stack = {
  database,
  portalPort,
  portalUrl: `http://localhost:${portalPort}`,
  websitePort,
  websiteUrl: `http://localhost:${websitePort}`,
  apiUrl: `http://localhost:${apiPort}`,
  apiDll: path.join(host, "bin/Debug/net10.0/BusinessSquare.Api.dll"),
  admin: { email: adminEmail, password: adminPassword },
  apiEnvironment: {
    ASPNETCORE_ENVIRONMENT: "E2E",
    ASPNETCORE_URLS: `http://localhost:${apiPort}`,
    ConnectionStrings__Default: serverConnection().replace(/Database=[^;]+/i, `Database=${database}`),
    Database__MigrateOnStartup: "true",
    Jwt__Secret: randomBytes(48).toString("base64"),
    AdminSeed__Email: adminEmail,
    AdminSeed__Password: adminPassword,
    RateLimits__AuthPerMinute: "1000",
    RateLimits__VisitorRequestsPerMinute: "1000",
    Crm__Provider: "StandIn",
    Crm__CheckEverySeconds: "1",
    Storage__LocalPath: path.join(process.env.TEMP ?? "/tmp", database),
  },
};
