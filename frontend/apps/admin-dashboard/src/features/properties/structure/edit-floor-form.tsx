import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useUpdateFloor } from "./use-update-floor";

type Props = { propertyId: string; floor: Schemas["FloorDto"]; close: () => void };

export function EditFloorForm({ propertyId, floor, close }: Props) {
  const t = useText();
  const rules = useRules();
  const update = useUpdateFloor(propertyId, floor.id);
  const { grossAreaSqm, version } = floor;
  const form = useApiForm<Schemas["UpdateFloorRequest"]>({ grossAreaSqm, version }, async (values) => {
    await update.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <Field label={t("structure.grossArea")} error={form.errorOf("grossAreaSqm")}>
          <Input type="number" step="0.01" dir="ltr" {...form.register("grossAreaSqm", rules.optionalNumber(0.01, 999999))} />
        </Field>

      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
