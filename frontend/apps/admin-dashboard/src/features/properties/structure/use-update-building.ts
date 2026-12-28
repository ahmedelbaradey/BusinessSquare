import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateBuilding(propertyId: string, buildingId: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateBuildingRequest"]) => unwrap(api.PUT("/api/v1/properties/{id}/buildings/{buildingId}", { params: { path: { id: propertyId, buildingId } }, body })));
}
