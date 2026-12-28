import type { Schemas } from "@bs/api-client";
import { Badge } from "@bs/ui";
import { useText } from "@/shared/use-text";

export function TenantStatusBadge({ status }: { status: Schemas["TenantStatus"] }) {
  const t = useText();
  return <Badge tone={status === "Active" ? "good" : "warning"}>{t(`tenantStatus.${status}`)}</Badge>;
}
