import { unwrap } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useDeleteBuilding(propertyId: string, buildingId: string) {
  const api = useApi();
  return useChange(() => unwrap(api.DELETE("/api/v1/properties/{id}/buildings/{buildingId}", { params: { path: { id: propertyId, buildingId } } })));
}
