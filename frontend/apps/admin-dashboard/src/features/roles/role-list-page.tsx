"use client";

import type { Schemas } from "@bs/api-client";
import { useCurrentUser } from "@bs/auth/client";
import { Badge, Card, DataTable } from "@bs/ui";
import Link from "next/link";
import { LinkButton } from "@/shared/link-button";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { DeleteRoleButton } from "./delete-role-button";
import { superAdmin, useRoleName } from "./use-role-name";
import { useRoles } from "./use-roles";

export function RoleListPage() {
  const t = useText();
  const roleName = useRoleName();
  const { isSuperAdmin } = useCurrentUser();
  return (
    <>
      <SectionHeader section="roles" subtitle={t("roles.subtitle")} actions={isSuperAdmin && <LinkButton href="/roles/new" icon="plus">{t("roles.create")}</LinkButton>} />
      <Card>
        <QueryView query={useRoles()}>
          {(roles) => (
            <DataTable
              caption={t("nav.roles")}
              rows={roles}
              rowKey={(x) => x.id}
              columns={[
                { header: t("form.name"), icon: "shield", cell: (x) => (x.name === superAdmin || !isSuperAdmin ? roleName(x.name) : <Link href={`/roles/${x.id}/edit`}>{roleName(x.name)}</Link>) },
                { header: t("form.type"), icon: "unit", cell: (x) => <Badge tone={x.isSystem ? "neutral" : "info"}>{t(x.isSystem ? "roles.builtIn" : "roles.custom")}</Badge> },
                { header: t("roles.permissions"), icon: "lock", numeric: true, cell: (x) => x.permissions.length },
                ...(isSuperAdmin ? [{ header: t("common.actions"), cell: (x: Schemas["RoleDto"]) => (x.isSystem ? "—" : <DeleteRoleButton role={x} />) }] : []),
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
