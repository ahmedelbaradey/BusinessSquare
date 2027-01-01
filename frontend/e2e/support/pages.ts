import { readdirSync } from "node:fs";
import path from "node:path";

const isGroup = (folder: string) => folder.startsWith("(");

/** Every page of an app, read from its folders, so that a new page is tested without anybody remembering to. */
function routesIn(folder: string, route = ""): string[] {
  return readdirSync(folder, { withFileTypes: true }).flatMap((x) => {
    if (x.isDirectory()) return routesIn(path.join(folder, x.name), isGroup(x.name) ? route : `${route}/${x.name}`);
    return x.name === "page.tsx" ? [route || "/"] : [];
  });
}

/** `folder` is inside "apps". */
export const pagesOf = (folder: string) => routesIn(path.resolve(__dirname, "../../apps", folder)).sort();

/** Puts a record in the address of a page about one: "/units/[id]/edit" needs an id for "units". */
export function addressOf(route: string, records: Record<string, string>) {
  if (!route.includes("[id]")) return route;
  const kind = route.split("/")[1]!;
  const id = records[kind];
  if (!id) throw new Error(`${route} is a new page. Prepare a record of "${kind}" for it in this test.`);
  return route.replace("[id]", id);
}
