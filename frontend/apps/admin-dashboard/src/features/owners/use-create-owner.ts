import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useCreateOwner() {
  const api = useApi();
  return useChange((body: Schemas["CreateOwnerCommand"]) => unwrap(api.POST("/api/v1/owners", { body })));
}
