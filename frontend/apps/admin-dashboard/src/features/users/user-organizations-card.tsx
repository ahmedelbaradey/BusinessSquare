import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { useText } from "@/shared/use-text";
import { ChangeOrganizationsForm } from "./change-organizations-form";

export function UserOrganizationsCard({ user }: { user: Schemas["UserDetailsDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const names = user.organizations.map((x) => format.text(x.name));
  return (
    <Card
      icon="case"
      title={t("users.organizations")}
      actions={<DialogButton icon="edit" label={t("users.changeOrganizations")}>{(close) => <ChangeOrganizationsForm user={user} close={close} />}</DialogButton>}
    >
      <p>{names.length > 0 ? names.join(t("common.listSeparator")) : t("users.noOrganizations")}</p>
    </Card>
  );
}
