import type { Schemas } from "@bs/api-client";
import { OrganizationPicker } from "@/features/organizations/organization-picker";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useSetUserOrganizations } from "./use-set-user-organizations";

type Props = { user: Schemas["UserDetailsDto"]; close: () => void };

export function ChangeOrganizationsForm({ user, close }: Props) {
  const save = useSetUserOrganizations(user.id);
  const form = useApiForm<Schemas["SetMembershipsRequest"]>({ organizationIds: user.organizations.map((x) => x.id) }, async (values) => {
    await save.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <OrganizationPicker value={form.watch("organizationIds")} onChange={(x) => form.setValue("organizationIds", x)} assigned={user.organizations} error={form.errorOf("organizationIds")} />
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
