import { Alert, Button, useIsReady } from "@bs/ui";
import type { ReactNode } from "react";
import { useText } from "@/shared/use-text";
import type { useVisitorForm } from "./use-visitor-form";

type State = Pick<ReturnType<typeof useVisitorForm>, "form" | "submit" | "busy" | "problem">;
type Props = { title: string; intro: string; state: State; children: ReactNode };

/** What all forms on the website have around their fields. */
export function VisitorForm({ title, intro, state: { form, submit, busy, problem }, children }: Props) {
  const t = useText();
  const isReady = useIsReady();
  return (
    <form ref={form} className="stack" method="post" onSubmit={submit} noValidate>
      <header>
        <h1>{title}</h1>
        <p>{intro}</p>
      </header>
      {problem && <Alert>{problem}</Alert>}
      <div className="form-grid">{children}</div>
      <p className="field-hint">{t("form.privacy")}</p>
      <div className="actions">
        <Button type="submit" className="call" busy={busy} disabled={!isReady}>
          {t("form.send")}
        </Button>
      </div>
    </form>
  );
}
