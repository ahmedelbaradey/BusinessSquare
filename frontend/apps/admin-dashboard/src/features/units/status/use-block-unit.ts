import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useBlockUnit(id: string) {
  const api = useApi();
  return useChange((body: Schemas["BlockUnitRequest"]) => unwrap(api.POST("/api/v1/units/{id}/block", { params: { path: { id } }, body })));
}
