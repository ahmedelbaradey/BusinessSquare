import type { Schemas } from "@bs/api-client";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { usePlanViewing } from "./use-plan-viewing";
import { useViewingEmployees } from "./use-viewing-employees";
import { ViewingTimeForm } from "./viewing-time-form";

type Props = { lead: Schemas["LeadDto"]; close: () => void };

/** For somebody who plans for others. The employee of the request is suggested. */
export function PlanViewingForm({ lead, close }: Props) {
  const t = useText();
  const plan = usePlanViewing("all", lead.id);
  return (
    <QueryView query={useViewingEmployees(lead.id)}>
      {(employees) => (
        <ViewingTimeForm
          initial={{ startsAt: "", employeeId: employees.find((x) => x.id === lead.employeeId)?.id ?? "" }}
          employees={employees.map((x) => ({ value: x.id, label: x.fullName }))}
          submitLabel={t("viewings.plan")}
          save={plan.mutateAsync}
          close={close}
        />
      )}
    </QueryView>
  );
}
