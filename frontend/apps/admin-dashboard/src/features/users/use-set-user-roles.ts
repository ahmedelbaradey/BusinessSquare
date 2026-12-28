import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useSetUserRoles(id: string) {
  const api = useApi();
  return useChange((body: Schemas["SetRolesRequest"]) => unwrap(api.PUT("/api/v1/users/{id}/roles", { params: { path: { id } }, body })));
}
