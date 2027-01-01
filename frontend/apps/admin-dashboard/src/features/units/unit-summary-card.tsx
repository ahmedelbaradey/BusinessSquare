import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card, DetailsList } from "@bs/ui";
import Link from "next/link";
import { useText } from "@/shared/use-text";
import { UnitLabel } from "./unit-label";

export function UnitSummaryCard({ unit }: { unit: Schemas["UnitDto"] }) {
  const t = useText();
  const { format } = useLocale();
  return (
    <Card icon="file" title={t("common.details")}>
      <DetailsList
        items={[
          { label: t("common.status"), value: <UnitLabel value={unit.label} /> },
          { label: t("units.publicName"), value: format.text({ ar: unit.nameAr ?? "", en: unit.nameEn ?? "" }) || "—" },
          { label: t("form.type"), value: t(`unitType.${unit.type}`) },
          { label: t("units.deliveryLevels"), value: unit.deliveryLevels.map((x) => t(`deliveryLevel.${x}`)).join(t("common.listSeparator")) || "—" },
          { label: t("units.area"), value: format.number(unit.areaSqm) },
          { label: t("units.capacity"), value: unit.capacity === null ? "—" : format.number(unit.capacity) },
          { label: t("units.property"), value: <Link href={`/properties/${unit.propertyId}`}>{format.text(unit.location?.property)}</Link> },
          { label: t("units.building"), value: format.text(unit.location?.building) },
          { label: t("units.floor"), value: unit.location ? format.number(unit.location.floorNumber) : "—" },
          { label: t("common.createdAt"), value: format.dateTime(unit.createdAt) },
        ]}
      />
      {(unit.descriptionAr || unit.descriptionEn) && <p>{format.text({ ar: unit.descriptionAr ?? "", en: unit.descriptionEn ?? "" })}</p>}
    </Card>
  );
}
