/** Names from the API's permission catalogue (Shared.Contracts/Permissions.cs). */
export const permissions = {
  dashboard: { view: "Dashboard.View" },
  organizations: { view: "Organizations.View", manage: "Organizations.Manage" },
  properties: { view: "Properties.View", create: "Properties.Create", edit: "Properties.Edit", delete: "Properties.Delete" },
  units: { view: "Units.View", create: "Units.Create", edit: "Units.Edit", delete: "Units.Delete", publish: "Units.Publish" },
  owners: { view: "Owners.View", manage: "Owners.Manage" },
  agreements: { view: "Agreements.View", manage: "Agreements.Manage" },
  tenants: { view: "Tenants.View", manage: "Tenants.Manage" },
} as const;
