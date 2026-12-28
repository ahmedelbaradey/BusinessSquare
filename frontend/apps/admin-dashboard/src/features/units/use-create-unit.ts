import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useCreateUnit() {
  const api = useApi();
  return useChange((body: Schemas["CreateUnitCommand"]) => unwrap(api.POST("/api/v1/units", { body })));
}
