import { Alert, Button } from "@bs/ui";
import { useErrorText } from "@/shared/use-error-text";
import { useText } from "@/shared/use-text";
import { useSendLeadNow } from "./use-send-lead-now";

/** For somebody who does not want to wait for the next try. */
export function SendLeadNowButton({ leadId }: { leadId: string }) {
  const t = useText();
  const errorText = useErrorText();
  const send = useSendLeadNow(leadId);
  return (
    <>
      {send.isError && <Alert>{errorText(send.error)}</Alert>}
      <div className="actions">
        <Button variant="secondary" icon="sync" busy={send.isPending} onClick={() => send.mutate()}>
          {t("leads.sendNow")}
        </Button>
      </div>
    </>
  );
}
