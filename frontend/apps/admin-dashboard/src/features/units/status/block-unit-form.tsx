import type { Schemas } from "@bs/api-client";
import { Field, Input, Textarea } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useBlockUnit } from "./use-block-unit";

export function BlockUnitForm({ unit, close }: { unit: Schemas["UnitDto"]; close: () => void }) {
  const t = useText();
  const rules = useRules();
  const block = useBlockUnit(unit.id);
  const form = useApiForm<Omit<Schemas["BlockUnitRequest"], "version">>({ reason: unit.blockReason ?? "", until: unit.blockedUntil ?? "" }, async (values) => {
    // The version on screen now, not when the form opened: the page may still have been reading the previous change.
    await block.mutateAsync({ ...values, version: unit.version });
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <Field label={t("units.blockReason")} error={form.errorOf("reason")} required>
        <Textarea {...form.register("reason", rules.text(500))} />
      </Field>
      <Field label={t("units.blockedUntil")} error={form.errorOf("until")} required>
        <Input type="date" {...form.register("until", rules.date)} />
      </Field>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
