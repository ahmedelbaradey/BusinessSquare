import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useEndOwnership } from "./use-end-ownership";

type Props = { propertyId: string; ownership: Schemas["PropertyOwnershipDto"]; close: () => void };

export function EndOwnershipForm({ propertyId, ownership, close }: Props) {
  const t = useText();
  const rules = useRules();
  const end = useEndOwnership(propertyId, ownership.id);
  const form = useApiForm<Schemas["EndOwnershipRequest"]>({ lastDay: "", version: ownership.version }, async (values) => {
    await end.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <Field label={t("ownership.lastDay")} error={form.errorOf("lastDay")} required>
          <Input type="date" {...form.register("lastDay", rules.date)} />
        </Field>

      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
