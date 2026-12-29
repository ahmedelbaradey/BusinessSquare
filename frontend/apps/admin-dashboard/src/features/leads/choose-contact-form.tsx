import type { Schemas } from "@bs/api-client";
import { Field, Select } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { QueryView } from "@/shared/query-view";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { useChooseLeadContact } from "./use-choose-lead-contact";
import { useLeadContacts } from "./use-lead-contacts";

type Props = { leadId: string; close: () => void };

/** The phone number belongs to one contact and the email to another. Somebody has to say who asked. */
export function ChooseContactForm({ leadId, close }: Props) {
  const t = useText();
  const rules = useRules();
  const choose = useChooseLeadContact(leadId);
  const form = useApiForm<Schemas["ChooseLeadContactRequest"]>({ contactId: "" }, async (values) => {
    await choose.mutateAsync(values);
    close();
  });
  const describe = (x: Schemas["LeadContactDto"]) => [x.name, x.phone, x.email, x.company].filter(Boolean).join(t("common.listSeparator"));
  return (
    <QueryView query={useLeadContacts(leadId)}>
      {(contacts) => (
        <form className="stack" onSubmit={form.submit} noValidate>
          <Field label={t("leads.contact")} error={form.errorOf("contactId")} hint={t("leads.contactHint")} required>
            <Select options={contacts.map((x) => ({ value: x.id, label: describe(x) }))} placeholder={t("common.choose")} {...form.register("contactId", rules.choice)} />
          </Field>
          <FormActions error={form.formError} busy={form.busy} onCancel={close} />
        </form>
      )}
    </QueryView>
  );
}
