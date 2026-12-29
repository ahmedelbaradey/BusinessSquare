import { unwrap } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useSendLeadNow(id: string) {
  const api = useApi();
  return useChange(() => unwrap(api.POST("/api/v1/leads/{id}/send-now", { params: { path: { id } } })));
}
