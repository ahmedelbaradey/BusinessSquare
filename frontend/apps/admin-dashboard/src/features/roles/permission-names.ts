import type { MessageKey } from "@/messages";

/** In the order they are shown. A module or action that is not listed here comes last, under its own name. */
export const moduleNames: Record<string, MessageKey> = {
  Dashboard: "nav.dashboard",
  Properties: "nav.properties",
  Units: "nav.units",
  Leads: "nav.leads",
  Viewings: "nav.viewings",
  Tenants: "nav.tenants",
  PortalUsers: "permission.portalUsers",
  Owners: "nav.owners",
  Agreements: "agreements.title",
  Organizations: "nav.organizations",
  Users: "permission.users",
};

export const actionNames: Record<string, MessageKey> = {
  View: "permission.View",
  ViewOwn: "permission.ViewOwn",
  Manage: "permission.Manage",
  ManageOwn: "permission.ManageOwn",
  Create: "permission.Create",
  Edit: "permission.Edit",
  Delete: "permission.Delete",
  Publish: "permission.Publish",
  ChangeCondition: "permission.ChangeCondition",
  ChangeAvailability: "permission.ChangeAvailability",
  Approve: "permission.Approve",
};
