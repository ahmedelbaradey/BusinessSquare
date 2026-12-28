import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateOwner(id: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateOwnerRequest"]) => unwrap(api.PUT("/api/v1/owners/{id}", { params: { path: { id } }, body })));
}
