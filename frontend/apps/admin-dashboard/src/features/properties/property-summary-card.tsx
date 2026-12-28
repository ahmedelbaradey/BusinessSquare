import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Badge, Card, DetailsList } from "@bs/ui";
import { useText } from "@/shared/use-text";

export function PropertySummaryCard({ property }: { property: Schemas["PropertyDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const { latitude, longitude } = property;
  return (
    <Card icon="file" title={t("common.details")}>
      <DetailsList
        items={[
          { label: t("properties.operator"), value: format.text(property.operatorName) },
          { label: t("properties.operatingModel"), value: t(`operatingModel.${property.operatingModel}`) },
          { label: t("common.status"), value: <Badge tone={property.isActive ? "good" : "neutral"}>{t(property.isActive ? "common.active" : "common.inactive")}</Badge> },
          { label: t("properties.governorate"), value: property.governorate },
          { label: t("properties.city"), value: property.city },
          { label: t("properties.address"), value: format.text({ ar: property.addressAr, en: property.addressEn }) },
          { label: t("properties.coordinates"), value: latitude !== null && longitude !== null ? <bdi>{`${latitude}, ${longitude}`}</bdi> : "—" },
          { label: t("common.createdAt"), value: format.dateTime(property.createdAt) },
        ]}
      />
      {(property.descriptionAr || property.descriptionEn) && <p>{format.text({ ar: property.descriptionAr ?? "", en: property.descriptionEn ?? "" })}</p>}
    </Card>
  );
}
