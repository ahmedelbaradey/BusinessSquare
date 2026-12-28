import type { MessageKey } from "@/messages";
import { useText } from "@/shared/use-text";

export const superAdmin = "SuperAdmin";

const builtIn: Record<string, MessageKey> = {
  SuperAdmin: "role.SuperAdmin",
  Management: "role.Management",
  BranchManager: "role.BranchManager",
  LeasingEmployee: "role.LeasingEmployee",
  Finance: "role.Finance",
  Operations: "role.Operations",
  Owner: "role.Owner",
  TenantAdministrator: "role.TenantAdministrator",
  TenantEmployee: "role.TenantEmployee",
};

/** Built-in roles are translated. Roles people made keep the name they were given. */
export function useRoleName() {
  const t = useText();
  return (name: string) => {
    const key = builtIn[name];
    return key ? t(key) : name;
  };
}
