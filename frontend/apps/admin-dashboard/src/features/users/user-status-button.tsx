import type { Schemas } from "@bs/api-client";
import { ConfirmButton } from "@/shared/confirm-button";
import { DialogButton } from "@/shared/dialog-button";
import { useText } from "@/shared/use-text";
import { SuspendUserForm } from "./suspend-user-form";
import { useSetUserStatus } from "./use-set-user-status";

export function UserStatusButton({ user }: { user: Schemas["UserDetailsDto"] }) {
  const t = useText();
  const setStatus = useSetUserStatus(user.id);
  if (user.accountStatus === "Active")
    return <DialogButton label={t("users.suspend")}>{(close) => <SuspendUserForm userId={user.id} close={close} />}</DialogButton>;
  return (
    <ConfirmButton
      label={t("users.reactivate")}
      question={t("users.confirmReactivate", { name: user.fullName })}
      variant="secondary"
      onConfirm={() => setStatus.mutateAsync({ status: "Active", reason: null })}
    />
  );
}
