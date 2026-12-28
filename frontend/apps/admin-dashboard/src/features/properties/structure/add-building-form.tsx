import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useAddBuilding } from "./use-add-building";

type Props = { propertyId: string; close: () => void };

export function AddBuildingForm({ propertyId, close }: Props) {
  const t = useText();
  const rules = useRules();
  const add = useAddBuilding(propertyId);
  const form = useApiForm<Schemas["AddBuildingRequest"]>({ code: "", nameAr: "", nameEn: "" }, async (values) => {
    await add.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <Field label={t("form.code.label")} error={form.errorOf("code")} required>
          <Input dir="ltr" {...form.register("code", rules.code)} />
        </Field>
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
