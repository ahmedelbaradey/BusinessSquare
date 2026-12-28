import type { Schemas } from "@bs/api-client";
import { Badge } from "@bs/ui";
import { useText } from "@/shared/use-text";

export function AccountStatusBadge({ status }: { status: Schemas["AccountStatus"] }) {
  const t = useText();
  return <Badge tone={status === "Active" ? "good" : "warning"}>{t(`accountStatus.${status}`)}</Badge>;
}
