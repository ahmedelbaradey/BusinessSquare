import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUnpublishUnit(id: string) {
  const api = useApi();
  return useChange((body: Schemas["PublicationRequest"]) => unwrap(api.POST("/api/v1/units/{id}/unpublish", { params: { path: { id } }, body })));
}
