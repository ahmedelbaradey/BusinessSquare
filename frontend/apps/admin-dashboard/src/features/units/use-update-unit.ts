import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateUnit(id: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateUnitRequest"]) => unwrap(api.PUT("/api/v1/units/{id}", { params: { path: { id } }, body })));
}
