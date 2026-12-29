import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Badge, type Column } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { agreementStatusTone } from "./agreement-status-tone";
import { usePlaceText } from "./use-place-text";

/** What is told about an agreement wherever agreements are listed. */
export function useAgreementColumns(): Column<Schemas["OwnershipAgreementDto"]>[] {
  const t = useText();
  const { format } = useLocale();
  const placeText = usePlaceText();
  return [
    { header: t("ownership.owner"), icon: "key", cell: (x) => format.text(x.ownerName) },
    { header: t("form.type"), icon: "unit", cell: (x) => t(`agreementType.${x.type}`) },
    { header: t("agreements.covers"), icon: "building", cell: (x) => (x.place ? placeText(x.place) : t(`agreementCoverage.${x.coverage}`)) },
    { header: t("agreements.start"), icon: "calendar", cell: (x) => format.date(x.startDate) },
    { header: t("agreements.end"), icon: "calendar", cell: (x) => (x.endDate ? format.date(x.endDate) : t("agreements.openEnded")) },
    { header: t("common.status"), icon: "flag", cell: (x) => <Badge tone={agreementStatusTone[x.status]}>{t(`agreementStatus.${x.status}`)}</Badge> },
  ];
}
