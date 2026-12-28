import type { Schemas } from "@bs/api-client";
import { Card, Field, Input, Select } from "@bs/ui";
import { OrganizationPicker } from "@/features/organizations/organization-picker";
import { RolePicker } from "@/features/roles/role-picker";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";

const languages = ["ar", "en"] as const;

export type UserValues = Schemas["CreateUserCommand"];
type Props = { existing?: Schemas["UserDetailsDto"]; onSave: (values: UserValues) => Promise<unknown>; onCancel: () => void };

/** Roles, organizations and status of an existing user are changed on the user's page, one at a time. */
export function UserForm({ existing, onSave, onCancel }: Props) {
  const t = useText();
  const rules = useRules();
  const form = useApiForm<UserValues>(
    {
      fullName: existing?.fullName ?? "",
      email: existing?.email ?? "",
      phoneNumber: existing?.phoneNumber ?? null,
      preferredLanguage: existing?.preferredLanguage ?? "ar",
      password: "",
      roles: [],
      organizationIds: [],
    },
    onSave,
  );
  return (
    <Card>
      <form className="stack" onSubmit={form.submit} noValidate>
        <div className="form-grid">
          <Field label={t("users.fullName")} error={form.errorOf("fullName")} required>
            <Input {...form.register("fullName", rules.text(200))} />
          </Field>
          <Field label={t("form.phone")} error={form.errorOf("phoneNumber")}>
            <Input type="tel" dir="ltr" {...form.register("phoneNumber", rules.optionalText(30))} />
          </Field>
          <Field label={t("users.language")} error={form.errorOf("preferredLanguage")} required>
            <Select options={languages.map((x) => ({ value: x, label: t(`language.${x}`) }))} {...form.register("preferredLanguage", rules.choice)} />
          </Field>
          {!existing && (
            <>
              <Field label={t("session.email")} error={form.errorOf("email")} hint={t("users.emailHint")} required>
                <Input type="email" autoComplete="off" dir="ltr" {...form.register("email", rules.text(256))} />
              </Field>
              {/* Readable on purpose: whoever creates the account has to pass this password on. */}
              <Field label={t("users.firstPassword")} error={form.errorOf("password")} hint={t("users.firstPasswordHint")} required>
                <Input autoComplete="off" spellCheck={false} dir="ltr" {...form.register("password", rules.password)} />
              </Field>
            </>
          )}
        </div>
        {!existing && (
          <>
            <RolePicker value={form.watch("roles")} onChange={(x) => form.setValue("roles", x)} error={form.errorOf("roles")} />
            <OrganizationPicker value={form.watch("organizationIds")} onChange={(x) => form.setValue("organizationIds", x)} error={form.errorOf("organizationIds")} />
          </>
        )}
        <FormActions error={form.formError} busy={form.busy} onCancel={onCancel} />
      </form>
    </Card>
  );
}
