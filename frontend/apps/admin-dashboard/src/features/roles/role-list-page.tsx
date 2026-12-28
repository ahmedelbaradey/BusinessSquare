"use client";

import { Badge, Card, DataTable, PageHeader } from "@bs/ui";
import Link from "next/link";
import { LinkButton } from "@/shared/link-button";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { DeleteRoleButton } from "./delete-role-button";
import { superAdmin, useRoleName } from "./use-role-name";
import { useRoles } from "./use-roles";

export function RoleListPage() {
  const t = useText();
  const roleName = useRoleName();
  return (
    <>
      <PageHeader title={t("nav.roles")} subtitle={t("roles.subtitle")} actions={<LinkButton href="/roles/new">{t("roles.create")}</LinkButton>} />
      <Card>
        <QueryView query={useRoles()}>
          {(roles) => (
            <DataTable
              caption={t("nav.roles")}
              rows={roles}
              rowKey={(x) => x.id}
              columns={[
                { header: t("form.name"), cell: (x) => (x.name === superAdmin ? roleName(x.name) : <Link href={`/roles/${x.id}/edit`}>{roleName(x.name)}</Link>) },
                { header: t("form.type"), cell: (x) => <Badge tone={x.isSystem ? "neutral" : "info"}>{t(x.isSystem ? "roles.builtIn" : "roles.custom")}</Badge> },
                { header: t("roles.permissions"), numeric: true, cell: (x) => (x.name === superAdmin ? t("common.all") : x.permissions.length) },
                { header: t("common.actions"), cell: (x) => (x.isSystem ? "—" : <DeleteRoleButton role={x} />) },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
