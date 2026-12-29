import type { Schemas } from "@bs/api-client";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useText } from "@/shared/use-text";
import { RoleFields } from "./role-fields";
import { useSetUserRoles } from "./use-set-user-roles";

type Props = { user: Schemas["UserDetailsDto"]; close: () => void };

export function ChangeRolesForm({ user, close }: Props) {
  const t = useText();
  const save = useSetUserRoles(user.id);
  const form = useApiForm<Schemas["SetRolesRequest"]>(
    { roles: user.roles, organizationRoles: user.organizationRoles.map(({ organizationId, roles }) => ({ organizationId, roles })) },
    async (values) => {
      await save.mutateAsync(values);
      close();
    },
  );
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <p>{t("users.rolesHint")}</p>
      <RoleFields
        value={{ roles: form.watch("roles"), organizationRoles: form.watch("organizationRoles") }}
        onChange={(x) => {
          form.setValue("roles", x.roles);
          form.setValue("organizationRoles", x.organizationRoles);
        }}
        held={user.organizationRoles}
        errorOf={form.errorOf}
      />
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
