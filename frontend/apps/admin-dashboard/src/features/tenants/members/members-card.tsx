import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { Card, DataTable, EmptyState } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { AddMemberForm } from "./add-member-form";
import { RemoveMemberButton } from "./remove-member-button";
import { useMembers } from "./use-members";

export function MembersCard({ tenant }: { tenant: Schemas["TenantDetailsDto"] }) {
  const t = useText();
  const canManage = usePermissionIn(permissions.portalUsers.manage)(tenant.servicingOrganizationId);
  return (
    <Card
      icon="users"
      title={t("members.title")}
      actions={canManage && <DialogButton icon="adduser" label={t("members.add")}>{(close) => <AddMemberForm tenantId={tenant.id} close={close} />}</DialogButton>}
    >
      <QueryView query={useMembers(tenant.id)}>
        {(members) =>
          members.length === 0 ? (
            <EmptyState title={t("members.none")} />
          ) : (
            <DataTable
              caption={t("members.title")}
              rows={members}
              rowKey={(x) => x.userId}
              columns={[
                { header: t("form.name"), icon: "users", cell: (x) => x.profile?.fullName ?? "—" },
                { header: t("session.email"), icon: "mail", cell: (x) => <bdi>{x.profile?.email ?? "—"}</bdi> },
                { header: t("members.role"), icon: "shield", cell: (x) => t(`memberRole.${x.role}`) },
                ...(canManage ? [{ header: t("common.actions"), cell: (x: Schemas["TenantMemberDto"]) => <RemoveMemberButton tenantId={tenant.id} member={x} /> }] : []),
              ]}
            />
          )
        }
      </QueryView>
    </Card>
  );
}
