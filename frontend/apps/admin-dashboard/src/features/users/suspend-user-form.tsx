import { Field, Textarea } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useSetUserStatus } from "./use-set-user-status";

export function SuspendUserForm({ userId, close }: { userId: string; close: () => void }) {
  const t = useText();
  const rules = useRules();
  const setStatus = useSetUserStatus(userId);
  const form = useApiForm({ reason: "" }, async ({ reason }) => {
    await setStatus.mutateAsync({ status: "Suspended", reason });
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <p>{t("users.suspendHint")}</p>
      <Field label={t("users.suspensionReason")} error={form.errorOf("reason")} required>
        <Textarea {...form.register("reason", rules.text(500))} />
      </Field>
      <FormActions error={form.formError} busy={form.busy} submitLabel={t("users.suspend")} onCancel={close} />
    </form>
  );
}
