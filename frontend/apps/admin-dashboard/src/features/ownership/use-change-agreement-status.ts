import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useChangeAgreementStatus(propertyId: string, agreementId: string) {
  const api = useApi();
  return useChange((body: Schemas["ChangeAgreementStatusRequest"]) => unwrap(api.PUT("/api/v1/properties/{propertyId}/agreements/{agreementId}/status", { params: { path: { propertyId, agreementId } }, body })));
}
