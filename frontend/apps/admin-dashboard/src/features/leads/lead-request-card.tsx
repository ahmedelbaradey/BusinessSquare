import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card, DetailsList } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { LeadInterest } from "./lead-interest";
import { useLeadSource } from "./use-lead-source";

/** What the visitor asked for and how to reach them. */
export function LeadRequestCard({ lead }: { lead: Schemas["LeadDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const sourceText = useLeadSource();
  return (
    <Card icon="user" title={t("leads.request")}>
      <DetailsList
        items={[
          { label: t("leads.phone"), value: <a href={`tel:${lead.phone}`}><bdi dir="ltr">{lead.phone}</bdi></a> },
          { label: t("leads.contactBy"), value: t(`contactMethod.${lead.contactBy}`) },
          { label: t("session.email"), value: lead.email && <a href={`mailto:${lead.email}`}><bdi>{lead.email}</bdi></a> },
          { label: t("leads.company"), value: lead.company && <bdi>{lead.company}</bdi> },
          { label: t("leads.interest"), value: <LeadInterest lead={lead} /> },
          ...(lead.unitId ? [] : [{ label: t("units.deliveryLevels"), value: lead.deliveryLevel && t(`deliveryLevel.${lead.deliveryLevel}`) }]),
          { label: t("leads.teamSize"), value: lead.teamSize && format.number(lead.teamSize) },
          { label: t("leads.moveInDate"), value: lead.moveInDate && format.date(lead.moveInDate) },
          { label: t("leads.source"), value: sourceText(lead.source, lead.utmCampaign) },
          { label: t("users.language"), value: t(lead.language === "ar" ? "language.ar" : "language.en") },
          { label: t("common.createdAt"), value: format.dateTime(lead.createdAt) },
          { label: t("leads.notes"), value: lead.notes && <bdi>{lead.notes}</bdi> },
        ]}
      />
    </Card>
  );
}
