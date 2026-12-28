import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useCreateProperty() {
  const api = useApi();
  return useChange((body: Schemas["CreatePropertyCommand"]) => unwrap(api.POST("/api/v1/properties", { body })));
}
