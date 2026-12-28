import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useEndOwnership(propertyId: string, ownershipId: string) {
  const api = useApi();
  return useChange((body: Schemas["EndOwnershipRequest"]) => unwrap(api.POST("/api/v1/properties/{propertyId}/ownerships/{ownershipId}/end", { params: { path: { propertyId, ownershipId } }, body })));
}
