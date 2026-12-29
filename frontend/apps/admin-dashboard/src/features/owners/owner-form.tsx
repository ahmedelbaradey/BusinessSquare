import type { Schemas } from "@bs/api-client";
import { Card, Field, Input, Select } from "@bs/ui";
import { useOrganizationOptions } from "@/features/organizations/use-organization-options";
import { FormActions } from "@/shared/form-actions";
import { permissions } from "@/shared/permissions";
import { SearchableSelect } from "@/shared/searchable-select";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";

const ownerTypes = ["Individual", "Company"] as const;

const useOptions = (search: string) => useOrganizationOptions(search, permissions.owners.manage);

export type OwnerValues = Schemas["CreateOwnerCommand"];
type Props = { existing?: Schemas["OwnerDto"]; onSave: (values: OwnerValues) => Promise<unknown>; onCancel: () => void };

export function OwnerForm({ existing, onSave, onCancel }: Props) {
  const t = useText();
  const rules = useRules();
  const form = useApiForm<OwnerValues>(
    {
      organizationId: existing?.registeredByOrganizationId ?? "",
      details: {
        type: existing?.type ?? "Individual",
        nameAr: existing?.nameAr ?? "",
        nameEn: existing?.nameEn ?? "",
        identificationNumber: existing?.identificationNumber ?? null,
        email: existing?.email ?? null,
        phone: existing?.phone ?? null,
      },
    },
    onSave,
  );
  return (
    <Card>
      <form className="stack" onSubmit={form.submit} noValidate>
        <div className="form-grid">
          {!existing && (
            <SearchableSelect
              label={t("owners.registeredBy")}
              value={form.watch("organizationId")}
              onChange={(value) => form.setValue("organizationId", value)}
              useOptions={useOptions}
              error={form.errorOf("organizationId")}
              required
            />
          )}
          <Field label={t("form.type")} error={form.errorOf("details.type")} required>
            <Select options={ownerTypes.map((x) => ({ value: x, label: t(`ownerType.${x}`) }))} {...form.register("details.type", rules.choice)} />
          </Field>
        <Field label={t("form.nameAr")} error={form.errorOf("details.nameAr")} required>
          <Input dir="rtl" lang="ar" {...form.register("details.nameAr", rules.text(200))} />
        </Field>
        <Field label={t("form.nameEn")} error={form.errorOf("details.nameEn")} required>
          <Input dir="ltr" lang="en" {...form.register("details.nameEn", rules.text(200))} />
        </Field>
        <Field label={t("owners.identification")} error={form.errorOf("details.identificationNumber")}>
          <Input dir="ltr" {...form.register("details.identificationNumber", rules.optionalText(50))} />
        </Field>
        <Field label={t("session.email")} error={form.errorOf("details.email")}>
          <Input type="email" dir="ltr" {...form.register("details.email", rules.optionalText(256))} />
        </Field>
        <Field label={t("form.phone")} error={form.errorOf("details.phone")}>
          <Input type="tel" dir="ltr" {...form.register("details.phone", rules.optionalText(30))} />
        </Field>

        </div>
        <FormActions error={form.formError} busy={form.busy} onCancel={onCancel} />
      </form>
    </Card>
  );
}
