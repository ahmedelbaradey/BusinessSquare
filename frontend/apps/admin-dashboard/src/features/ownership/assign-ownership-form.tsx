import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { SearchableSelect } from "@/shared/searchable-select";
import { useOwnerOptions } from "@/features/owners/use-owner-options";
import { useAssignOwnership } from "./use-assign-ownership";

type Props = { propertyId: string; close: () => void };

export function AssignOwnershipForm({ propertyId, close }: Props) {
  const t = useText();
  const rules = useRules();
  const assign = useAssignOwnership(propertyId);
  const form = useApiForm<Schemas["AssignOwnershipRequest"]>({ ownerId: "", sharePercentage: 100, effectiveFrom: "", effectiveTo: null }, async (values) => {
    await assign.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <SearchableSelect
          label={t("ownership.owner")}
          value={form.watch("ownerId")}
          onChange={(value) => form.setValue("ownerId", value)}
          useOptions={useOwnerOptions}
          error={form.errorOf("ownerId")}
          required
        />
        <Field label={t("ownership.share")} error={form.errorOf("sharePercentage")} required>
          <Input type="number" step="any" dir="ltr" {...form.register("sharePercentage", rules.number(0.0001, 100))} />
        </Field>
        <Field label={t("ownership.from")} error={form.errorOf("effectiveFrom")} required>
          <Input type="date" {...form.register("effectiveFrom", rules.date)} />
        </Field>
        <Field label={t("ownership.toOptional")} error={form.errorOf("effectiveTo")}>
          <Input type="date" {...form.register("effectiveTo", rules.optionalDate)} />
        </Field>

      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
