import { Alert, Button, Dialog, type IconName } from "@bs/ui";
import { useState } from "react";
import { useErrorText } from "./use-error-text";
import { useText } from "./use-text";

type Props = { label: string; icon?: IconName; question: string; variant?: "danger" | "secondary"; onConfirm: () => Promise<unknown> };

/** Asks before a step with consequences, and stays open to say why if it is refused. Red unless told otherwise. */
export function ConfirmButton({ label, question, variant = "danger", icon = variant === "danger" ? "close" : "check", onConfirm }: Props) {
  const t = useText();
  const errorText = useErrorText();
  const [open, setOpen] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const confirm = async () => {
    setBusy(true);
    setError(null);
    try {
      await onConfirm();
      setOpen(false);
    } catch (reason) {
      setError(errorText(reason));
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <Button variant={variant} icon={icon} onClick={() => setOpen(true)}>
        {label}
      </Button>
      {open && (
        <Dialog title={label} onClose={() => setOpen(false)}>
          <div className="stack">
            <p>{question}</p>
            {error && <Alert>{error}</Alert>}
            <div className="actions">
              <Button variant={variant === "danger" ? "danger" : "primary"} icon={icon} busy={busy} onClick={confirm}>
                {label}
              </Button>
              <Button variant="secondary" onClick={() => setOpen(false)}>
                {t("common.cancel")}
              </Button>
            </div>
          </div>
        </Dialog>
      )}
    </>
  );
}
