import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useAddMember(tenantId: string) {
  const api = useApi();
  return useChange((body: Schemas["AddTenantMemberRequest"]) => unwrap(api.POST("/api/v1/tenants/{id}/members", { params: { path: { id: tenantId } }, body })));
}
