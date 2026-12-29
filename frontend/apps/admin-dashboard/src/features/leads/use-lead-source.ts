import type { Schemas } from "@bs/api-client";
import { useText } from "@/shared/use-text";

/** "Campaign: autumn", or just the source when no campaign is known. */
export function useLeadSource() {
  const t = useText();
  return (source: Schemas["LeadSource"], campaign: string | null) => {
    const name = t(`leadSource.${source}`);
    return campaign ? t("leads.sourceWithCampaign", { source: name, campaign }) : name;
  };
}
