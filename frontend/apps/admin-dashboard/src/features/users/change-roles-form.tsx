import type { Schemas } from "@bs/api-client";
import { RolePicker } from "@/features/roles/role-picker";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useText } from "@/shared/use-text";
import { useSetUserRoles } from "./use-set-user-roles";

type Props = { user: Schemas["UserDetailsDto"]; close: () => void };

export function ChangeRolesForm({ user, close }: Props) {
  const t = useText();
  const save = useSetUserRoles(user.id);
  const form = useApiForm<Schemas["SetRolesRequest"]>({ roles: user.roles }, async (values) => {
    await save.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <p>{t("users.rolesHint")}</p>
      <RolePicker value={form.watch("roles")} onChange={(x) => form.setValue("roles", x)} error={form.errorOf("roles")} />
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
