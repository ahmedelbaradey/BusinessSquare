"use client";

import { Card, Field, Input, Notice, PageHeader } from "@bs/ui";
import { useRouter } from "next/navigation";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useChangePassword } from "./use-change-password";

export function ChangePasswordPage() {
  const t = useText();
  const rules = useRules();
  const router = useRouter();
  const change = useChangePassword();
  const form = useApiForm({ currentPassword: "", newPassword: "", repeated: "" }, ({ currentPassword, newPassword }) =>
    change.mutateAsync({ currentPassword, newPassword }),
  );
  return (
    <>
      <PageHeader icon="lock" title={t("account.changePassword")} subtitle={t("account.changePasswordHint")} />
      <Card>
        {change.isSuccess ? (
          <Notice>{t("account.passwordChanged")}</Notice>
        ) : (
          <form className="stack" onSubmit={form.submit} noValidate>
            <div className="form-grid">
              <Field label={t("account.currentPassword")} error={form.errorOf("currentPassword")} required>
                <Input type="password" autoComplete="current-password" dir="ltr" {...form.register("currentPassword", rules.password)} />
              </Field>
              <Field label={t("account.newPassword")} error={form.errorOf("newPassword")} hint={t("account.passwordRules")} required>
                <Input type="password" autoComplete="new-password" dir="ltr" {...form.register("newPassword", rules.password)} />
              </Field>
              <Field label={t("account.repeatPassword")} error={form.errorOf("repeated")} required>
                <Input
                  type="password"
                  autoComplete="new-password"
                  dir="ltr"
                  {...form.register("repeated", { ...rules.password, validate: (value, all) => value === all.newPassword || t("account.passwordsDiffer") })}
                />
              </Field>
            </div>
            <FormActions error={form.formError} busy={form.busy} onCancel={() => router.push("/")} />
          </form>
        )}
      </Card>
    </>
  );
}
