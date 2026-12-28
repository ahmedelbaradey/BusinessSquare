import { unwrap } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useDeleteRole(id: string) {
  const api = useApi();
  return useChange(() => unwrap(api.DELETE("/api/v1/roles/{id}", { params: { path: { id } } })));
}
