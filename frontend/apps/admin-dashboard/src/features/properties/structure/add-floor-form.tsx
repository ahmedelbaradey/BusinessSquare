import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useAddFloor } from "./use-add-floor";

type Props = { propertyId: string; buildingId: string; close: () => void };

export function AddFloorForm({ propertyId, buildingId, close }: Props) {
  const t = useText();
  const rules = useRules();
  const add = useAddFloor(propertyId, buildingId);
  const form = useApiForm<Schemas["AddFloorRequest"]>({ number: 0, grossAreaSqm: null }, async (values) => {
    await add.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <Field label={t("structure.floorNumber")} error={form.errorOf("number")} required>
          <Input type="number" step="1" dir="ltr" {...form.register("number", rules.number(-10, 200))} />
        </Field>
        <Field label={t("structure.grossArea")} error={form.errorOf("grossAreaSqm")}>
          <Input type="number" step="0.01" dir="ltr" {...form.register("grossAreaSqm", rules.optionalNumber(0.01, 999999))} />
        </Field>

      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
