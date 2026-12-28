import { execFileSync } from "node:child_process";
import { rmSync } from "node:fs";
import { stack } from "./stack";

export default function dropDatabase() {
  if (!stack.database.startsWith("businesssquare_e2e_")) throw new Error(`Refusing to drop ${stack.database}`);
  rmSync(stack.apiEnvironment.Storage__LocalPath, { recursive: true, force: true });
  if (process.env.CI) return; // the database server is thrown away with the job
  const sql = `DROP DATABASE IF EXISTS "${stack.database}" WITH (FORCE)`;
  execFileSync("docker", ["exec", "business-square-postgres-1", "psql", "-U", "businesssquare", "-d", "postgres", "-c", sql]);
}
