import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateProperty(id: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdatePropertyRequest"]) => unwrap(api.PUT("/api/v1/properties/{id}", { params: { path: { id } }, body })));
}
