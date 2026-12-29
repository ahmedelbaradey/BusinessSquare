import type { Schemas } from "@bs/api-client";
import { useText } from "@/shared/use-text";

type Props = { lead: Pick<Schemas["LeadDto"], "employeeName" | "proposedEmployeeName"> };

/** Who has the request, and who will get it once the CRM has confirmed it. */
export function LeadEmployee({ lead }: Props) {
  const t = useText();
  if (lead.proposedEmployeeName) return t("leads.employeeWaiting", { name: lead.proposedEmployeeName });
  return lead.employeeName ?? t("leads.notAssigned");
}
