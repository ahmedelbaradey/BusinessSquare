import type { Schemas } from "@bs/api-client";
import { Card } from "@bs/ui";
import { useRoleName } from "@/features/roles/use-role-name";
import { DialogButton } from "@/shared/dialog-button";
import { useText } from "@/shared/use-text";
import { ChangeRolesForm } from "./change-roles-form";

export function UserRolesCard({ user }: { user: Schemas["UserDetailsDto"] }) {
  const t = useText();
  const roleName = useRoleName();
  return (
    <Card icon="shield" title={t("users.roles")} actions={<DialogButton icon="edit" label={t("users.changeRoles")}>{(close) => <ChangeRolesForm user={user} close={close} />}</DialogButton>}>
      <p>{user.roles.map(roleName).join(t("common.listSeparator"))}</p>
    </Card>
  );
}
