import type { IconName } from "@bs/ui";
import type { MessageKey } from "@/messages";

type Section = { href: string; text: MessageKey; icon: IconName };

/** The parts of the dashboard: one name, one address and one icon each, wherever they are mentioned. */
export const sections = {
  dashboard: { href: "/", text: "nav.dashboard", icon: "home" },
  properties: { href: "/properties", text: "nav.properties", icon: "building" },
  units: { href: "/units", text: "nav.units", icon: "door" },
  leads: { href: "/leads", text: "nav.leads", icon: "phone" },
  myLeads: { href: "/my-leads", text: "nav.myLeads", icon: "phone" },
  viewings: { href: "/viewings", text: "nav.viewings", icon: "calendar" },
  myViewings: { href: "/my-viewings", text: "nav.myViewings", icon: "calendar" },
  tenants: { href: "/tenants", text: "nav.tenants", icon: "users" },
  owners: { href: "/owners", text: "nav.owners", icon: "key" },
  agreements: { href: "/agreements", text: "nav.agreements", icon: "file" },
  organizations: { href: "/organizations", text: "nav.organizations", icon: "case" },
  users: { href: "/users", text: "nav.users", icon: "user" },
  roles: { href: "/roles", text: "nav.roles", icon: "shield" },
} as const satisfies Record<string, Section>;

export type SectionName = keyof typeof sections;
