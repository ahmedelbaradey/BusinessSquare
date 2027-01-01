import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useText } from "@/shared/use-text";

type Props = { lead: Pick<Schemas["LeadListItemDto"], "unitCode" | "property" | "city" | "areaSqm"> };

/** The unit somebody asked for and where it is, or else the space they look for. */
export function LeadInterest({ lead }: Props) {
  const t = useText();
  const { format } = useLocale();
  const separator = t("common.listSeparator");
  if (lead.unitCode) return <><bdi>{lead.unitCode}</bdi>{separator}{format.text(lead.property)}</>;
  return (
    <>
      {t("leads.anySpace")}
      {lead.areaSqm !== null && <>{separator}{t("leads.areaWanted", { area: format.number(lead.areaSqm) })}</>}
      {lead.city && <>{separator}<bdi>{lead.city}</bdi></>}
    </>
  );
}
