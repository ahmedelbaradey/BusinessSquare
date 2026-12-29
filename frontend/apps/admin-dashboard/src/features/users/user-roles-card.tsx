import type { Schemas } from "@bs/api-client";
import { useCurrentUser } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Card, DetailsList } from "@bs/ui";
import { useRoleName } from "@/features/roles/use-role-name";
import { DialogButton } from "@/shared/dialog-button";
import { useText } from "@/shared/use-text";
import { ChangeRolesForm } from "./change-roles-form";

/** What the user may do, and where. */
export function UserRolesCard({ user }: { user: Schemas["UserDetailsDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const roleName = useRoleName();
  const { isSuperAdmin } = useCurrentUser();
  const list = (roles: string[]) => roles.map(roleName).join(t("common.listSeparator"));
  return (
    <Card icon="shield" title={t("users.roles")} actions={isSuperAdmin && <DialogButton icon="edit" label={t("users.changeRoles")}>{(close) => <ChangeRolesForm user={user} close={close} />}</DialogButton>}>
      <DetailsList
        items={[
          ...user.organizationRoles.map((x) => ({ label: format.text(x.organizationName), value: list(x.roles) })),
          ...(user.roles.length > 0 ? [{ label: t("users.otherAccess"), value: list(user.roles) }] : []),
        ]}
      />
    </Card>
  );
}
