import type { Schemas } from "@bs/api-client";
import { Field, Select } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { QueryView } from "@/shared/query-view";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useAssignLead } from "./use-assign-lead";
import { useLeadEmployees } from "./use-lead-employees";

type Props = { lead: Schemas["LeadDto"]; close: () => void };

export function AssignLeadForm({ lead, close }: Props) {
  const t = useText();
  const rules = useRules();
  const assign = useAssignLead(lead.id);
  const form = useApiForm<{ employeeId: string }>({ employeeId: "" }, async ({ employeeId }) => {
    await assign.mutateAsync({ employeeId, version: lead.version });
    close();
  });
  return (
    <QueryView query={useLeadEmployees(lead.id)}>
      {(employees) => (
        <form className="stack" onSubmit={form.submit} noValidate>
          <Field label={t("leads.employee")} error={form.errorOf("employeeId")} hint={employees.length === 0 ? t("leads.noEmployees") : t("leads.assignHint")} required>
            <Select options={employees.map((x) => ({ value: x.id, label: x.fullName }))} placeholder={t("common.choose")} {...form.register("employeeId", rules.choice)} />
          </Field>
          <FormActions error={form.formError} busy={form.busy} submitLabel={t("leads.assign")} onCancel={close} />
        </form>
      )}
    </QueryView>
  );
}
