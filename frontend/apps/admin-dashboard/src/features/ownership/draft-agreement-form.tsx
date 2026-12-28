import type { Schemas } from "@bs/api-client";
import { Field, Input } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { SearchableSelect } from "@/shared/searchable-select";
import { useOwnerOptions } from "@/features/owners/use-owner-options";
import { useDraftAgreement } from "./use-draft-agreement";

type Props = { propertyId: string; type: Schemas["AgreementType"]; close: () => void };

export function DraftAgreementForm({ propertyId, type, close }: Props) {
  const t = useText();
  const rules = useRules();
  const draft = useDraftAgreement(propertyId);
  const form = useApiForm<Schemas["DraftAgreementRequest"]>({ ownerId: "", type, referenceNumber: "", startDate: "", endDate: null }, async (values) => {
    await draft.mutateAsync(values);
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
        <Field label={t("agreements.reference")} error={form.errorOf("referenceNumber")} required>
          <Input dir="ltr" {...form.register("referenceNumber", rules.text(50))} />
        </Field>
        <Field label={t("agreements.start")} error={form.errorOf("startDate")} required>
          <Input type="date" {...form.register("startDate", rules.date)} />
        </Field>
        <Field label={t("agreements.endOptional")} error={form.errorOf("endDate")}>
          <Input type="date" {...form.register("endDate", rules.optionalDate)} />
        </Field>

      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
