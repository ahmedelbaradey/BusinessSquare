import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useAddBuilding(propertyId: string) {
  const api = useApi();
  return useChange((body: Schemas["AddBuildingRequest"]) => unwrap(api.POST("/api/v1/properties/{id}/buildings", { params: { path: { id: propertyId } }, body })));
}
