import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useAssignOwnership(propertyId: string) {
  const api = useApi();
  return useChange((body: Schemas["AssignOwnershipRequest"]) => unwrap(api.POST("/api/v1/properties/{propertyId}/ownerships", { params: { path: { propertyId } }, body })));
}
