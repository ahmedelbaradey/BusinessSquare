import type { Schemas } from "@bs/api-client";
import { ConfirmButton } from "@/shared/confirm-button";
import { useText } from "@/shared/use-text";
import { useRemoveMember } from "./use-remove-member";

type Props = { tenantId: string; member: Schemas["TenantMemberDto"] };

export function RemoveMemberButton({ tenantId, member }: Props) {
  const t = useText();
  const remove = useRemoveMember(tenantId, member.userId);
  return <ConfirmButton label={t("members.remove")} question={t("members.confirmRemove", { name: member.profile?.fullName ?? "—" })} onConfirm={() => remove.mutateAsync()} />;
}
