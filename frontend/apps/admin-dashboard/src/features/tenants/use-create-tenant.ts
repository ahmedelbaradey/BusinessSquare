import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useCreateTenant() {
  const api = useApi();
  return useChange((body: Schemas["CreateTenantCommand"]) => unwrap(api.POST("/api/v1/tenants", { body })));
}
