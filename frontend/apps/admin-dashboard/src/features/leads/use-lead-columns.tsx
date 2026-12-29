import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import type { Column } from "@bs/ui";
import Link from "next/link";
import { useText } from "@/shared/use-text";
import { useLeadSource } from "./use-lead-source";

/** What every list of requests shows. `path` is where a request opens. */
export function useLeadColumns(path: string): Column<Schemas["LeadListItemDto"]>[] {
  const t = useText();
  const { format } = useLocale();
  const sourceText = useLeadSource();
  return [
    { header: t("leads.lead"), icon: "user", cell: (x) => <Link href={`${path}/${x.id}`}><bdi>{x.name}</bdi></Link> },
    { header: t("leads.interest"), icon: "door", cell: (x) => <><bdi>{x.unitCode}</bdi>{t("common.listSeparator")}{format.text(x.property)}</> },
    { header: t("leads.source"), icon: "globe", cell: (x) => sourceText(x.source, x.campaign) },
    { header: t("common.createdAt"), icon: "calendar", cell: (x) => format.dateTime(x.createdAt) },
  ];
}
