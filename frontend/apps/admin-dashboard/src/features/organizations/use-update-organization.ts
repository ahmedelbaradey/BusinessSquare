import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateOrganization(id: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateOrganizationRequest"]) => unwrap(api.PUT("/api/v1/organizations/{id}", { params: { path: { id } }, body })));
}
