import type { Schemas } from "@bs/api-client";
import { ConfirmButton } from "@/shared/confirm-button";
import { useText } from "@/shared/use-text";
import { useDeleteRole } from "./use-delete-role";

export function DeleteRoleButton({ role }: { role: Schemas["RoleDto"] }) {
  const t = useText();
  const remove = useDeleteRole(role.id);
  return <ConfirmButton label={t("common.delete")} question={t("roles.confirmDelete", { name: role.name })} onConfirm={() => remove.mutateAsync()} />;
}
