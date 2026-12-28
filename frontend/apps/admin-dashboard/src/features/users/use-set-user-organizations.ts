import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useSetUserOrganizations(id: string) {
  const api = useApi();
  return useChange((body: Schemas["SetMembershipsRequest"]) => unwrap(api.PUT("/api/v1/users/{id}/memberships", { params: { path: { id } }, body })));
}
