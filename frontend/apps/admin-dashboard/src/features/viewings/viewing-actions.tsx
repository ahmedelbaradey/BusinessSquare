import type { Schemas } from "@bs/api-client";
import { ConfirmButton } from "@/shared/confirm-button";
import { DialogButton } from "@/shared/dialog-button";
import { useText } from "@/shared/use-text";
import { hasBegun } from "./has-begun";
import { RescheduleOwnViewingForm } from "./reschedule-own-viewing-form";
import { RescheduleViewingForm } from "./reschedule-viewing-form";
import { useCancelViewing } from "./use-cancel-viewing";
import { ViewingOutcomeForm } from "./viewing-outcome-form";
import type { ViewingScope } from "./viewing-scope";

/** What can still be done with a planned viewing. */
export function ViewingActions({ scope, viewing }: { scope: ViewingScope; viewing: Schemas["ViewingDto"] }) {
  const t = useText();
  const cancel = useCancelViewing(scope, viewing.id);
  return (
    <div className="actions">
      {hasBegun(viewing) && (
        <DialogButton icon="check" variant="primary" label={t("viewings.recordOutcome")}>
          {(close) => <ViewingOutcomeForm scope={scope} viewing={viewing} close={close} />}
        </DialogButton>
      )}
      <DialogButton icon="calendar" label={t("viewings.reschedule")}>
        {(close) => (scope === "all" ? <RescheduleViewingForm viewing={viewing} close={close} /> : <RescheduleOwnViewingForm viewing={viewing} close={close} />)}
      </DialogButton>
      <ConfirmButton label={t("viewings.cancel")} question={t("viewings.confirmCancel")} onConfirm={() => cancel.mutateAsync({ version: viewing.version })} />
    </div>
  );
}
