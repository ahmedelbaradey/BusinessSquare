"use client";

import { EmptyState } from "@bs/ui";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { RolePermissionsForm } from "./role-permissions-form";
import { useRoleName } from "./use-role-name";
import { useRoles } from "./use-roles";

export function EditRolePage({ id }: { id: string }) {
  const t = useText();
  const roleName = useRoleName();
  return (
    <QueryView query={useRoles()}>
      {(roles) => {
        const role = roles.find((x) => x.id === id);
        if (!role) return <EmptyState title={t("common.nothingFound")} />;
        return (
          <>
            <SectionHeader section="roles" title={roleName(role.name)} subtitle={t("roles.editHint")} />
            <RolePermissionsForm role={role} />
          </>
        );
      }}
    </QueryView>
  );
}
