import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useAddFloor(propertyId: string, buildingId: string) {
  const api = useApi();
  return useChange((body: Schemas["AddFloorRequest"]) => unwrap(api.POST("/api/v1/properties/{id}/buildings/{buildingId}/floors", { params: { path: { id: propertyId, buildingId } }, body })));
}
