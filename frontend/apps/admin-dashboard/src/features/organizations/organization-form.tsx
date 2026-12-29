import type { Schemas } from "@bs/api-client";
import { useCurrentUser } from "@bs/auth/client";
import { Card, Checkbox, Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { permissions } from "@/shared/permissions";
import { SearchableSelect } from "@/shared/searchable-select";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useOrganizationOptions } from "./use-organization-options";

const useOptions = (search: string) => useOrganizationOptions(search, permissions.organizations.manage);

export type OrganizationValues = Schemas["CreateOrganizationCommand"] & { isActive: boolean };
type Props = { existing?: Schemas["OrganizationDto"]; onSave: (values: OrganizationValues) => Promise<unknown>; onCancel: () => void };

export function OrganizationForm({ existing, onSave, onCancel }: Props) {
  const t = useText();
  const rules = useRules();
  const { isSuperAdmin } = useCurrentUser();
  const form = useApiForm<OrganizationValues>(
    {
      code: existing?.code ?? "",
      nameAr: existing?.nameAr ?? "",
      nameEn: existing?.nameEn ?? "",
      parentOrganizationId: existing?.parentOrganizationId ?? null,
      commercialRegistrationNumber: existing?.commercialRegistrationNumber ?? null,
      taxNumber: existing?.taxNumber ?? null,
      isActive: existing?.isActive ?? true,
    },
    onSave,
  );
  return (
    <Card>
      <form className="stack" onSubmit={form.submit} noValidate>
        <div className="form-grid">
          {!existing && (
            <>
              <SearchableSelect
                label={t(isSuperAdmin ? "organizations.parentOptional" : "organizations.parent")}
                value={form.watch("parentOrganizationId") ?? ""}
                onChange={(value) => form.setValue("parentOrganizationId", value || null)}
                useOptions={useOptions}
                error={form.errorOf("parentOrganizationId")}
                required={!isSuperAdmin}
              />
              <Field label={t("form.code.label")} error={form.errorOf("code")} required>
                <Input dir="ltr" {...form.register("code", rules.code)} />
              </Field>
            </>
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

        </div>
        {existing && <Checkbox label={t("common.active")} {...form.register("isActive")} />}
        <FormActions error={form.formError} busy={form.busy} onCancel={onCancel} />
      </form>
    </Card>
  );
}
