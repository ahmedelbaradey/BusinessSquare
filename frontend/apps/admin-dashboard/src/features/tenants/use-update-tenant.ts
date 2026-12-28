import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateTenant(id: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateTenantRequest"]) => unwrap(api.PUT("/api/v1/tenants/{id}", { params: { path: { id } }, body })));
}
