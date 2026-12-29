import { useCurrentUser, type CurrentUser } from "@bs/auth/client";
import { usePathname } from "next/navigation";
import { permissions } from "@/shared/permissions";
import { sections, type SectionName } from "@/shared/sections";

const holds = (permission: string) => (user: CurrentUser) => user.permissions.includes(permission);

const isShown: Record<SectionName, (user: CurrentUser) => boolean> = {
  dashboard: holds(permissions.dashboard.view),
  properties: holds(permissions.properties.view),
  units: holds(permissions.units.view),
  leads: holds(permissions.leads.view),
  myLeads: holds(permissions.leads.viewOwn),
  viewings: holds(permissions.viewings.view),
  myViewings: holds(permissions.viewings.manageOwn),
  tenants: holds(permissions.tenants.view),
  owners: holds(permissions.owners.view),
  agreements: holds(permissions.agreements.view),
  organizations: holds(permissions.organizations.view),
  users: holds(permissions.users.view),
  roles: holds(permissions.users.view),
};

/** The sections the user may open, in menu order, and which one is open now. */
export function useVisibleSections() {
  const pathname = usePathname();
  const user = useCurrentUser();
  return (Object.keys(sections) as SectionName[])
    .filter((name) => isShown[name](user))
    .map((name) => ({ ...sections[name], isCurrent: name === "dashboard" ? pathname === "/" : pathname.startsWith(sections[name].href) }));
}
