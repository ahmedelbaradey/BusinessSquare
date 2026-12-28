import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useChangePassword() {
  const api = useApi();
  return useChange((body: Schemas["ChangePasswordCommand"]) => unwrap(api.POST("/api/v1/auth/change-password", { body })));
}
