import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card, DetailsList } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { TenantStatusBadge } from "./tenant-status-badge";

export function TenantSummaryCard({ tenant }: { tenant: Schemas["TenantDetailsDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const leftToRight = (value: string | null) => value && <bdi>{value}</bdi>;
  return (
    <Card icon="file" title={t("common.details")}>
      <DetailsList
        items={[
          { label: t("common.status"), value: <TenantStatusBadge status={tenant.status} /> },
          { label: t("tenants.servedBy"), value: format.text(tenant.servicingOrganizationName) },
          { label: t("tenants.contactEmail"), value: leftToRight(tenant.contactEmail) },
          { label: t("tenants.contactPhone"), value: leftToRight(tenant.contactPhone) },
          { label: t("form.commercialRegistration"), value: leftToRight(tenant.commercialRegistrationNumber) },
          { label: t("form.taxNumber"), value: leftToRight(tenant.taxNumber) },
        ]}
      />
    </Card>
  );
}
