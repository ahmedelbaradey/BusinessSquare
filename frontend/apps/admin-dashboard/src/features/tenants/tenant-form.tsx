import type { Schemas } from "@bs/api-client";
import { Card, Field, Input, Select } from "@bs/ui";
import { useOrganizationOptions } from "@/features/organizations/use-organization-options";
import { FormActions } from "@/shared/form-actions";
import { permissions } from "@/shared/permissions";
import { SearchableSelect } from "@/shared/searchable-select";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";

const statuses = ["Active", "Suspended"] as const;

const useOptions = (search: string) => useOrganizationOptions(search, permissions.tenants.manage);

export type TenantValues = Schemas["CreateTenantCommand"] & { status: Schemas["TenantStatus"] };
type Props = { existing?: Schemas["TenantDetailsDto"]; onSave: (values: TenantValues) => Promise<unknown>; onCancel: () => void };

export function TenantForm({ existing, onSave, onCancel }: Props) {
  const t = useText();
  const rules = useRules();
  const form = useApiForm<TenantValues>(
    {
      servicingOrganizationId: existing?.servicingOrganizationId ?? "",
      nameAr: existing?.nameAr ?? "",
      nameEn: existing?.nameEn ?? "",
      commercialRegistrationNumber: existing?.commercialRegistrationNumber ?? null,
      taxNumber: existing?.taxNumber ?? null,
      contactEmail: existing?.contactEmail ?? null,
      contactPhone: existing?.contactPhone ?? null,
      status: existing?.status ?? "Active",
    },
    onSave,
  );
  return (
    <Card>
      <form className="stack" onSubmit={form.submit} noValidate>
        <div className="form-grid">
          {!existing && (
            <SearchableSelect
              label={t("tenants.servedBy")}
              value={form.watch("servicingOrganizationId")}
              onChange={(value) => form.setValue("servicingOrganizationId", value)}
              useOptions={useOptions}
              error={form.errorOf("servicingOrganizationId")}
              required
            />
          )}
          <Field label={t("form.nameAr")} error={form.errorOf("nameAr")} required>
            <Input dir="rtl" lang="ar" {...form.register("nameAr", rules.text(200))} />
          </Field>
          <Field label={t("form.nameEn")} error={form.errorOf("nameEn")} required>
            <Input dir="ltr" lang="en" {...form.register("nameEn", rules.text(200))} />
          </Field>
          <Field label={t("form.commercialRegistration")} error={form.errorOf("commercialRegistrationNumber")}>
            <Input dir="ltr" {...form.register("commercialRegistrationNumber", rules.optionalText(50))} />
          </Field>
          <Field label={t("form.taxNumber")} error={form.errorOf("taxNumber")}>
            <Input dir="ltr" {...form.register("taxNumber", rules.optionalText(50))} />
          </Field>
          <Field label={t("tenants.contactEmail")} error={form.errorOf("contactEmail")}>
            <Input type="email" dir="ltr" {...form.register("contactEmail", rules.optionalText(256))} />
          </Field>
          <Field label={t("tenants.contactPhone")} error={form.errorOf("contactPhone")}>
            <Input type="tel" dir="ltr" {...form.register("contactPhone", rules.optionalText(30))} />
          </Field>
          {existing && (
            <Field label={t("common.status")} error={form.errorOf("status")} hint={t("tenants.statusHint")} required>
              <Select options={statuses.map((x) => ({ value: x, label: t(`tenantStatus.${x}`) }))} {...form.register("status", rules.choice)} />
            </Field>
          )}
        </div>
        <FormActions error={form.formError} busy={form.busy} onCancel={onCancel} />
      </form>
    </Card>
  );
}
