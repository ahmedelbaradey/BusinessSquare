import { usePermissionIn } from "@bs/auth/client";
import { Card, DataTable, EmptyState } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { AgreementActions } from "./agreement-actions";
import { DraftAgreementForm } from "./draft-agreement-form";
import type { OperatedProperty } from "./operated-property";
import { useAgreementColumns } from "./use-agreement-columns";
import { useAgreements } from "./use-agreements";

export function AgreementsCard({ property }: { property: OperatedProperty }) {
  const t = useText();
  const columns = useAgreementColumns();
  const canManage = usePermissionIn(permissions.agreements.manage)(property.operatorOrganizationId);
  const canApprove = usePermissionIn(permissions.agreements.approve)(property.operatorOrganizationId);
  return (
    <Card
      icon="file"
      title={t("agreements.title")}
      actions={canManage && <DialogButton icon="file" label={t("agreements.draft")}>{(close) => <DraftAgreementForm propertyId={property.id} close={close} />}</DialogButton>}
    >
      <QueryView query={useAgreements(property.id)}>
        {(rows) =>
          rows.length === 0 ? (
            <EmptyState title={t("agreements.none")} />
          ) : (
            <DataTable
              caption={t("agreements.title")}
              rows={rows}
              rowKey={(x) => x.id}
              columns={[
                { header: t("agreements.reference"), icon: "hash", cell: (x) => <bdi>{x.referenceNumber}</bdi> },
                ...columns,
                ...(canApprove ? [{ header: t("common.actions"), cell: (x: (typeof rows)[number]) => <AgreementActions propertyId={property.id} agreement={x} /> }] : []),
              ]}
            />
          )
        }
      </QueryView>
    </Card>
  );
}
