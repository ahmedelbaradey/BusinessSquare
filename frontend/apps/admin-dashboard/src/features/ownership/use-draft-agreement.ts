import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useDraftAgreement(propertyId: string) {
  const api = useApi();
  return useChange((body: Schemas["DraftAgreementRequest"]) => unwrap(api.POST("/api/v1/properties/{propertyId}/agreements", { params: { path: { propertyId } }, body })));
}
