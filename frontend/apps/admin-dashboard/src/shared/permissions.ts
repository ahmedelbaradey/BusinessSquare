/** Names from the API's permission catalogue (Shared.Contracts/Permissions.cs). */
export const permissions = {
  dashboard: { view: "Dashboard.View" },
  organizations: { view: "Organizations.View", manage: "Organizations.Manage" },
  properties: { view: "Properties.View", create: "Properties.Create", edit: "Properties.Edit", delete: "Properties.Delete" },
  units: {
    view: "Units.View",
    create: "Units.Create",
    edit: "Units.Edit",
    delete: "Units.Delete",
    publish: "Units.Publish",
    changeCondition: "Units.ChangeCondition",
    changeAvailability: "Units.ChangeAvailability",
  },
  owners: { view: "Owners.View", manage: "Owners.Manage" },
  agreements: { view: "Agreements.View", manage: "Agreements.Manage", approve: "Agreements.Approve" },
  tenants: { view: "Tenants.View", manage: "Tenants.Manage" },
  leads: { view: "Leads.View", manage: "Leads.Manage", viewOwn: "Leads.ViewOwn" },
  viewings: { view: "Viewings.View", manage: "Viewings.Manage", manageOwn: "Viewings.ManageOwn" },
  portalUsers: { view: "PortalUsers.View", manage: "PortalUsers.Manage" },
  users: { view: "Users.View" },
} as const;
