import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

type Upload = { kind: Schemas["UnitMediaKind"]; file: File };

export function useUploadMedia(unitId: string) {
  const api = useApi();
  return useChange(({ kind, file }: Upload) => {
    const form = new FormData();
    form.set("kind", kind);
    form.set("file", file);
    return unwrap(
      api.POST("/api/v1/units/{id}/media", {
        params: { path: { id: unitId } },
        body: {},
        bodySerializer: () => form,
      }),
    );
  });
}
