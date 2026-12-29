import { egyptClock, egyptInstant } from "@bs/localization";
import { Field, Input, Select } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";

export type ViewingTime = { startsAt: string; employeeId: string };
type Props = {
  /** What to start from, with the time as the clock shows it in Egypt. */
  initial: ViewingTime;
  /** Who may show the unit. Left out for somebody who plans only for themselves. */
  employees?: { value: string; label: string }[];
  submitLabel: string;
  save: (time: ViewingTime) => Promise<unknown>;
  close: () => void;
};

/** When a unit is shown, in Egyptian time, and by whom. */
export function ViewingTimeForm({ initial, employees, submitLabel, save, close }: Props) {
  const t = useText();
  const rules = useRules();
  const form = useApiForm<ViewingTime>(initial, async ({ startsAt, employeeId }) => {
    await save({ startsAt: egyptInstant(startsAt), employeeId });
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <Field label={t("viewings.when")} error={form.errorOf("startsAt")} hint={t("viewings.tellVisitor")} required>
        <Input type="datetime-local" min={egyptClock(Date.now())} max="9999-12-31T23:59" {...form.register("startsAt", rules.date)} />
      </Field>
      {employees && (
        <Field label={t("viewings.employee")} error={form.errorOf("employeeId")} required>
          <Select options={employees} placeholder={t("common.choose")} {...form.register("employeeId", rules.choice)} />
        </Field>
      )}
      <FormActions error={form.formError} busy={form.busy} submitLabel={submitLabel} onCancel={close} />
    </form>
  );
}
