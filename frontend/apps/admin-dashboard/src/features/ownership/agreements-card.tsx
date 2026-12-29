import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Badge, Card, DataTable, EmptyState } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { AgreementActions } from "./agreement-actions";
import { agreementStatusTone } from "./agreement-status-tone";
import { DraftAgreementForm } from "./draft-agreement-form";
import { useAgreements } from "./use-agreements";

/** An agreement is always of the kind the property is operated under, so a property the company owns outright has none. */
export function AgreementsCard({ property }: { property: Schemas["PropertyDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const canManage = usePermissionIn(permissions.agreements.manage)(property.operatorOrganizationId);
  const canApprove = usePermissionIn(permissions.agreements.approve)(property.operatorOrganizationId);
  const query = useAgreements(property.id);
  const type = property.operatingModel;
  if (type === "CompanyOwned") return null;
  return (
    <Card
      icon="file"
      title={t("agreements.title")}
      actions={canManage && <DialogButton icon="file" label={t("agreements.draft")}>{(close) => <DraftAgreementForm propertyId={property.id} type={type} close={close} />}</DialogButton>}
    >
      <QueryView query={query}>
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
                { header: t("ownership.owner"), icon: "key", cell: (x) => format.text(x.ownerName) },
                { header: t("form.type"), icon: "unit", cell: (x) => t(`operatingModel.${x.type}`) },
                { header: t("agreements.start"), icon: "calendar", cell: (x) => format.date(x.startDate) },
                { header: t("agreements.end"), icon: "calendar", cell: (x) => (x.endDate ? format.date(x.endDate) : t("agreements.openEnded")) },
                { header: t("common.status"), icon: "flag", cell: (x) => <Badge tone={agreementStatusTone[x.status]}>{t(`agreementStatus.${x.status}`)}</Badge> },
                ...(canApprove ? [{ header: t("common.actions"), cell: (x: Schemas["OwnershipAgreementDto"]) => <AgreementActions propertyId={property.id} agreement={x} /> }] : []),
              ]}
            />
          )
        }
      </QueryView>
    </Card>
  );
}
