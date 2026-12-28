import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useSetPermissions(id: string) {
  const api = useApi();
  return useChange((body: Schemas["SetPermissionsRequest"]) => unwrap(api.PUT("/api/v1/roles/{id}/permissions", { params: { path: { id } }, body })));
}
