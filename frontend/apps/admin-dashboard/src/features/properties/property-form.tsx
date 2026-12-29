import type { Schemas } from "@bs/api-client";
import { Card, Checkbox, Field, Input, Select, Textarea } from "@bs/ui";
import { useOrganizationOptions } from "@/features/organizations/use-organization-options";
import { FormActions } from "@/shared/form-actions";
import { permissions } from "@/shared/permissions";
import { SearchableSelect } from "@/shared/searchable-select";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { operatingModels } from "./operating-models";

const useOptions = (search: string) => useOrganizationOptions(search, permissions.properties.create);

export type PropertyValues = Schemas["CreatePropertyCommand"] & { isActive: boolean };
type Props = { existing?: Schemas["PropertyDto"]; onSave: (values: PropertyValues) => Promise<unknown>; onCancel: () => void };

export function PropertyForm({ existing, onSave, onCancel }: Props) {
  const t = useText();
  const rules = useRules();
  const form = useApiForm<PropertyValues>(
    {
      operatorOrganizationId: existing?.operatorOrganizationId ?? "",
      code: existing?.code ?? "",
      operatingModel: existing?.operatingModel ?? "CompanyOwned",
      isActive: existing?.isActive ?? true,
      details: {
        nameAr: existing?.nameAr ?? "",
        nameEn: existing?.nameEn ?? "",
        descriptionAr: existing?.descriptionAr ?? null,
        descriptionEn: existing?.descriptionEn ?? null,
        governorate: existing?.governorate ?? "",
        city: existing?.city ?? "",
        addressAr: existing?.addressAr ?? "",
        addressEn: existing?.addressEn ?? "",
        latitude: existing?.latitude ?? null,
        longitude: existing?.longitude ?? null,
      },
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
                label={t("properties.operator")}
                value={form.watch("operatorOrganizationId")}
                onChange={(value) => form.setValue("operatorOrganizationId", value)}
                useOptions={useOptions}
                error={form.errorOf("operatorOrganizationId")}
                required
              />
              <Field label={t("form.code.label")} error={form.errorOf("code")} required>
                <Input dir="ltr" {...form.register("code", rules.code)} />
              </Field>
              <Field label={t("properties.operatingModel")} error={form.errorOf("operatingModel")} required>
                <Select options={operatingModels.map((x) => ({ value: x, label: t(`operatingModel.${x}`) }))} {...form.register("operatingModel", rules.choice)} />
              </Field>
            </>
          )}
        <Field label={t("form.nameAr")} error={form.errorOf("details.nameAr")} required>
          <Input dir="rtl" lang="ar" {...form.register("details.nameAr", rules.text(200))} />
        </Field>
        <Field label={t("form.nameEn")} error={form.errorOf("details.nameEn")} required>
          <Input dir="ltr" lang="en" {...form.register("details.nameEn", rules.text(200))} />
        </Field>
        <Field label={t("properties.governorate")} error={form.errorOf("details.governorate")} required>
          <Input {...form.register("details.governorate", rules.text(100))} />
        </Field>
        <Field label={t("properties.city")} error={form.errorOf("details.city")} required>
          <Input {...form.register("details.city", rules.text(100))} />
        </Field>
        <Field label={t("properties.addressAr")} error={form.errorOf("details.addressAr")} required>
          <Input dir="rtl" lang="ar" {...form.register("details.addressAr", rules.text(500))} />
        </Field>
        <Field label={t("properties.addressEn")} error={form.errorOf("details.addressEn")} required>
          <Input dir="ltr" lang="en" {...form.register("details.addressEn", rules.text(500))} />
        </Field>
        <Field label={t("properties.latitude")} error={form.errorOf("details.latitude")}>
          <Input type="number" step="any" dir="ltr" {...form.register("details.latitude", rules.optionalNumber(-90, 90))} />
        </Field>
        <Field label={t("properties.longitude")} error={form.errorOf("details.longitude")}>
          <Input type="number" step="any" dir="ltr" {...form.register("details.longitude", rules.optionalNumber(-180, 180))} />
        </Field>
        <Field label={t("form.descriptionAr")} error={form.errorOf("details.descriptionAr")} wide>
          <Textarea dir="rtl" lang="ar" {...form.register("details.descriptionAr", rules.optionalText(4000))} />
        </Field>
        <Field label={t("form.descriptionEn")} error={form.errorOf("details.descriptionEn")} wide>
          <Textarea dir="ltr" lang="en" {...form.register("details.descriptionEn", rules.optionalText(4000))} />
        </Field>

        </div>
        {existing && <Checkbox label={t("common.active")} {...form.register("isActive")} />}
        <FormActions error={form.formError} busy={form.busy} onCancel={onCancel} />
      </form>
    </Card>
  );
}
