import type { MessageKey } from "@/messages";
import { actionNames, moduleNames } from "./permission-names";

export type PermissionGroup = { module: string; permissions: string[] };

const partsOf = (permission: string) => permission.split(".") as [string, string];

/** Listed names first, in their order. */
function byPosition(names: Record<string, MessageKey>) {
  const order = Object.keys(names);
  const position = (x: string) => (order.includes(x) ? order.indexOf(x) : order.length);
  return (a: string, b: string) => position(a) - position(b) || a.localeCompare(b);
}

/** Turns ["Units.View", "Units.Edit", …] into one group per module. */
export function groupPermissions(permissions: string[]): PermissionGroup[] {
  const modules = [...new Set(permissions.map((x) => partsOf(x)[0]))].sort(byPosition(moduleNames));
  const inOrder = byPosition(actionNames);
  return modules.map((module) => ({
    module,
    permissions: permissions.filter((x) => partsOf(x)[0] === module).sort((a, b) => inOrder(partsOf(a)[1], partsOf(b)[1])),
  }));
}
