import type { Schemas } from "@bs/api-client";
import { egyptClock } from "@bs/localization";
import { useText } from "@/shared/use-text";
import { useRescheduleViewing } from "./use-reschedule-viewing";
import { ViewingTimeForm } from "./viewing-time-form";

type Props = { viewing: Schemas["ViewingDto"]; close: () => void };

export function RescheduleOwnViewingForm({ viewing, close }: Props) {
  const t = useText();
  const reschedule = useRescheduleViewing("mine", viewing.id);
  return (
    <ViewingTimeForm
      initial={{ startsAt: egyptClock(viewing.startsAt), employeeId: viewing.employeeId }}
      submitLabel={t("viewings.reschedule")}
      save={(time) => reschedule.mutateAsync({ ...time, version: viewing.version })}
      close={close}
    />
  );
}
