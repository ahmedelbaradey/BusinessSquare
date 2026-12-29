import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Card, DataTable, EmptyState } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { AssignOwnershipForm } from "./assign-ownership-form";
import { EndOwnershipForm } from "./end-ownership-form";
import type { OperatedProperty } from "./operated-property";
import { useOwnerships } from "./use-ownerships";

export function OwnershipsCard({ property }: { property: OperatedProperty }) {
  const propertyId = property.id;
  const t = useText();
  const { format } = useLocale();
  const canManage = usePermissionIn(permissions.agreements.manage)(property.operatorOrganizationId);
  return (
    <Card
      icon="key"
      title={t("ownership.title")}
      actions={canManage && <DialogButton icon="plus" label={t("ownership.assign")}>{(close) => <AssignOwnershipForm propertyId={propertyId} close={close} />}</DialogButton>}
    >
      <QueryView query={useOwnerships(propertyId)}>
        {(rows) =>
          rows.length === 0 ? (
            <EmptyState title={t("ownership.none")} />
          ) : (
            <DataTable
              caption={t("ownership.title")}
              rows={rows}
              rowKey={(x) => x.id}
              columns={[
                { header: t("ownership.owner"), icon: "key", cell: (x) => format.text(x.ownerName) },
                { header: t("ownership.share"), icon: "percent", numeric: true, cell: (x) => format.percent(x.sharePercentage) },
                { header: t("ownership.from"), icon: "calendar", cell: (x) => format.date(x.effectiveFrom) },
                { header: t("ownership.to"), icon: "calendar", cell: (x) => (x.effectiveTo ? format.date(x.effectiveTo) : t("ownership.ongoing")) },
                {
                  header: t("common.actions"),
                  cell: (x) =>
                    canManage && !x.effectiveTo ? (
                      <DialogButton icon="close" label={t("ownership.end")}>{(close) => <EndOwnershipForm propertyId={propertyId} ownership={x} close={close} />}</DialogButton>
                    ) : (
                      "—"
                    ),
                },
              ]}
            />
          )
        }
      </QueryView>
    </Card>
  );
}
