import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateFloor(propertyId: string, floorId: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateFloorRequest"]) => unwrap(api.PUT("/api/v1/properties/{id}/floors/{floorId}", { params: { path: { id: propertyId, floorId } }, body })));
}
