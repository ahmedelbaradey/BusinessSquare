// Runs the Postman collection against the built API, on a database that exists only for this run.
import { execFileSync, spawn } from "node:child_process";
import { randomBytes } from "node:crypto";
import { appendFileSync, existsSync, mkdirSync, openSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import path from "node:path";
import newman from "newman";

const here = import.meta.dirname;
const host = path.resolve(here, "../../src/Hosts/BusinessSquare.Api");
const reports = path.join(here, "reports");
const baseUrl = "http://127.0.0.1:5290";
const database = `businesssquare_postman_${Date.now()}`;
const storage = path.join(tmpdir(), database);
const secret = (prefix = "") => prefix + randomBytes(24).toString("hex");
const admin = { email: "admin@postman.local", password: secret("Aa1!") };

function serverConnection() {
  const fromEnvironment = process.env.ConnectionStrings__Default;
  if (fromEnvironment) return fromEnvironment;
  const file = path.join(host, "appsettings.Development.local.json");
  if (!existsSync(file)) throw new Error("Run scripts/init-dev.ps1 first, or set ConnectionStrings__Default.");
  return JSON.parse(readFileSync(file, "utf8").replace(/^\uFEFF/, "")).ConnectionStrings.Default;
}

function startApi() {
  const log = openSync(path.join(reports, "api.log"), "w");
  return spawn("dotnet", [path.join(host, "bin/Debug/net10.0/BusinessSquare.Api.dll")], {
    stdio: ["ignore", log, log],
    env: {
      ...process.env,
      ASPNETCORE_ENVIRONMENT: "Postman",
      ASPNETCORE_URLS: baseUrl,
      ConnectionStrings__Default: serverConnection().replace(/Database=[^;]+/i, `Database=${database}`),
      Database__MigrateOnStartup: "true",
      Jwt__Secret: secret(),
      AdminSeed__Email: admin.email,
      AdminSeed__Password: admin.password,
      Storage__LocalPath: storage,
      Crm__Provider: "StandIn",
      Crm__CheckEverySeconds: "1",
    },
  });
}

async function waitUntilReady(api) {
  for (const deadline = Date.now() + 60_000; Date.now() < deadline; ) {
    if (api.exitCode !== null) throw new Error("The API stopped. See tests/postman/reports/api.log");
    const ready = await fetch(`${baseUrl}/health/ready`).then((x) => x.ok, () => false);
    if (ready) return;
    await new Promise((resolve) => setTimeout(resolve, 300));
  }
  throw new Error("The API did not start within a minute. See tests/postman/reports/api.log");
}

const runCollection = () =>
  new Promise((resolve, reject) =>
    newman.run(
      {
        collection: path.join(here, "BusinessSquare.postman_collection.json"),
        workingDir: here,
        envVar: [
          { key: "baseUrl", value: baseUrl },
          { key: "adminEmail", value: admin.email },
          { key: "adminPassword", value: admin.password },
          { key: "userPassword", value: secret("Aa1!") },
        ],
        reporters: ["cli", "htmlextra"],
        reporter: {
          cli: { noBanner: true, noSuccessAssertions: true },
          htmlextra: { export: path.join(reports, "postman.html"), title: "Business Square API", skipSensitiveData: true, omitRequestBodies: true, omitResponseBodies: true, skipHeaders: ["Authorization"] },
        },
      },
      (error, summary) => (error ? reject(error) : resolve(summary.run)),
    ),
  );

function writeJobSummary({ stats, failures }) {
  if (!process.env.GITHUB_STEP_SUMMARY) return;
  const rows = failures.map((x) => `| ${x.source?.name ?? ""} | ${(x.error.test ?? x.error.name) + ": " + x.error.message} |`.replaceAll("\n", " "));
  const lines = [
    "## Postman",
    `${stats.requests.total} requests, ${stats.assertions.total} checks, ${failures.length} failures`,
    ...(rows.length ? ["", "| Request | Failure |", "|---|---|", ...rows] : []),
  ];
  appendFileSync(process.env.GITHUB_STEP_SUMMARY, lines.join("\n") + "\n");
}

// A CI database server is thrown away with its job; the development one is not.
function dropDatabase() {
  if (process.env.CI) return;
  const sql = `DROP DATABASE IF EXISTS "${database}" WITH (FORCE)`;
  execFileSync("docker", ["exec", "business-square-postgres-1", "psql", "-U", "businesssquare", "-d", "postgres", "-c", sql]);
}

mkdirSync(reports, { recursive: true });
const api = startApi();
try {
  await waitUntilReady(api);
  const run = await runCollection();
  writeJobSummary(run);
  process.exitCode = run.failures.length ? 1 : 0;
} finally {
  api.kill();
  dropDatabase();
  rmSync(storage, { recursive: true, force: true });
}
