import { Alert, Button } from "@bs/ui";
import { useText } from "./use-text";

type Props = { error: string | null; busy: boolean; submitLabel?: string; onCancel: () => void };

export function FormActions({ error, busy, submitLabel, onCancel }: Props) {
  const t = useText();
  return (
    <>
      {error && <Alert>{error}</Alert>}
      <div className="actions">
        <Button type="submit" icon="check" busy={busy}>
          {submitLabel ?? t("common.save")}
        </Button>
        <Button variant="secondary" onClick={onCancel}>
          {t("common.cancel")}
        </Button>
      </div>
    </>
  );
}
