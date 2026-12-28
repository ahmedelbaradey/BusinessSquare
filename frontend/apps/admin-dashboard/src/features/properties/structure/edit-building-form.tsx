import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useUpdateBuilding } from "./use-update-building";

type Props = { propertyId: string; building: Schemas["BuildingDto"]; close: () => void };

export function EditBuildingForm({ propertyId, building, close }: Props) {
  const t = useText();
  const rules = useRules();
  const update = useUpdateBuilding(propertyId, building.id);
  const { nameAr, nameEn, version } = building;
  const form = useApiForm<Schemas["UpdateBuildingRequest"]>({ nameAr, nameEn, version }, async (values) => {
    await update.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <Field label={t("form.nameAr")} error={form.errorOf("nameAr")} required>
          <Input dir="rtl" lang="ar" {...form.register("nameAr", rules.text(200))} />
        </Field>
        <Field label={t("form.nameEn")} error={form.errorOf("nameEn")} required>
          <Input dir="ltr" lang="en" {...form.register("nameEn", rules.text(200))} />
        </Field>

      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
