import type { Schemas } from "@bs/api-client";
import { Field, Input, Select } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useAddMember } from "./use-add-member";

const roles = ["Employee", "Administrator"] as const;

export function AddMemberForm({ tenantId, close }: { tenantId: string; close: () => void }) {
  const t = useText();
  const rules = useRules();
  const add = useAddMember(tenantId);
  const form = useApiForm<Schemas["AddTenantMemberRequest"]>({ email: "", role: "Employee" }, async (values) => {
    await add.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <Field label={t("session.email")} error={form.errorOf("email")} hint={t("members.emailHint")} required>
          <Input type="email" autoComplete="off" dir="ltr" {...form.register("email", rules.text(256))} />
        </Field>
        <Field label={t("members.role")} error={form.errorOf("role")} required>
          <Select options={roles.map((x) => ({ value: x, label: t(`memberRole.${x}`) }))} {...form.register("role", rules.choice)} />
        </Field>
      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
