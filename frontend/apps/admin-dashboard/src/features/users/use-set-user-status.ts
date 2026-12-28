import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useSetUserStatus(id: string) {
  const api = useApi();
  return useChange((body: Schemas["SetStatusRequest"]) => unwrap(api.PUT("/api/v1/users/{id}/status", { params: { path: { id } }, body })));
}
