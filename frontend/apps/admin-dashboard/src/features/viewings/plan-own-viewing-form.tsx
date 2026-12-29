import { useText } from "@/shared/use-text";
import { usePlanViewing } from "./use-plan-viewing";
import { ViewingTimeForm } from "./viewing-time-form";

export function PlanOwnViewingForm({ leadId, close }: { leadId: string; close: () => void }) {
  const t = useText();
  const plan = usePlanViewing("mine", leadId);
  return <ViewingTimeForm initial={{ startsAt: "", employeeId: "" }} submitLabel={t("viewings.plan")} save={plan.mutateAsync} close={close} />;
}
