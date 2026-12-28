import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card, DetailsList } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { AccountStatusBadge } from "./account-status-badge";

export function UserSummaryCard({ user }: { user: Schemas["UserDetailsDto"] }) {
  const t = useText();
  const { format } = useLocale();
  return (
    <Card icon="file" title={t("common.details")}>
      <DetailsList
        items={[
          { label: t("common.status"), value: <AccountStatusBadge status={user.accountStatus} /> },
          ...(user.accountStatus === "Suspended" ? [{ label: t("users.suspensionReason"), value: user.lastStatusReason }] : []),
          { label: t("form.phone"), value: user.phoneNumber && <bdi>{user.phoneNumber}</bdi> },
          { label: t("users.language"), value: t(user.preferredLanguage === "en" ? "language.en" : "language.ar") },
          { label: t("common.createdAt"), value: format.dateTime(user.createdAt) },
        ]}
      />
    </Card>
  );
}
