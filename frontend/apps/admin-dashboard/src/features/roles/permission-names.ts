import type { MessageKey } from "@/messages";

/** In the order they are shown. A module or action that is not listed here comes last, under its own name. */
export const moduleNames: Record<string, MessageKey> = {
  Dashboard: "nav.dashboard",
  Properties: "nav.properties",
  Units: "nav.units",
  Tenants: "nav.tenants",
  Owners: "nav.owners",
  Agreements: "agreements.title",
  Organizations: "nav.organizations",
};

export const actionNames: Record<string, MessageKey> = {
  View: "permission.View",
  Manage: "permission.Manage",
  Create: "permission.Create",
  Edit: "permission.Edit",
  Delete: "permission.Delete",
  Publish: "permission.Publish",
};
