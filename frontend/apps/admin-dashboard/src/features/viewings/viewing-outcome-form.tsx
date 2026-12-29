import type { Schemas } from "@bs/api-client";
import { Field, Select } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useRecordViewingOutcome } from "./use-record-viewing-outcome";
import type { ViewingOutcome } from "./viewing-outcome";
import type { ViewingScope } from "./viewing-scope";

type Props = { scope: ViewingScope; viewing: Schemas["ViewingDto"]; close: () => void };

const outcomes: ViewingOutcome[] = ["Interested", "NotSuitable", "DidNotAttend"];

export function ViewingOutcomeForm({ scope, viewing, close }: Props) {
  const t = useText();
  const rules = useRules();
  const record = useRecordViewingOutcome(scope, viewing.id);
  const form = useApiForm<{ outcome: ViewingOutcome | "" }>({ outcome: "" }, async ({ outcome }) => {
    if (outcome) await record.mutateAsync({ outcome, version: viewing.version });
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <Field label={t("viewings.outcome")} error={form.errorOf("outcome")} hint={t("viewings.outcomeHint")} required>
        <Select options={outcomes.map((x) => ({ value: x, label: t(`viewingOutcome.${x}`) }))} placeholder={t("common.choose")} {...form.register("outcome", rules.choice)} />
      </Field>
      <FormActions error={form.formError} busy={form.busy} submitLabel={t("viewings.recordOutcome")} onCancel={close} />
    </form>
  );
}
