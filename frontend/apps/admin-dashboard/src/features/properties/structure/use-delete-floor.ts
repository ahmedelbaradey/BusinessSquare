import { unwrap } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useDeleteFloor(propertyId: string, floorId: string) {
  const api = useApi();
  return useChange(() => unwrap(api.DELETE("/api/v1/properties/{id}/floors/{floorId}", { params: { path: { id: propertyId, floorId } } })));
}
