import type { Schemas } from "@bs/api-client";
import { egyptClock } from "@bs/localization";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { useRescheduleViewing } from "./use-reschedule-viewing";
import { useViewingEmployees } from "./use-viewing-employees";
import { ViewingTimeForm } from "./viewing-time-form";

type Props = { viewing: Schemas["ViewingDto"]; close: () => void };

/** Changes the time or the person. Whoever has the viewing now can keep it, also when they could not be chosen any more. */
export function RescheduleViewingForm({ viewing, close }: Props) {
  const t = useText();
  const reschedule = useRescheduleViewing("all", viewing.id);
  const current = { id: viewing.employeeId, fullName: viewing.employeeName ?? "—" };
  return (
    <QueryView query={useViewingEmployees(viewing.leadId)}>
      {(employees) => (
        <ViewingTimeForm
          initial={{ startsAt: egyptClock(viewing.startsAt), employeeId: viewing.employeeId }}
          employees={(employees.some((x) => x.id === current.id) ? employees : [current, ...employees]).map((x) => ({ value: x.id, label: x.fullName }))}
          submitLabel={t("viewings.reschedule")}
          save={(time) => reschedule.mutateAsync({ ...time, version: viewing.version })}
          close={close}
        />
      )}
    </QueryView>
  );
}
