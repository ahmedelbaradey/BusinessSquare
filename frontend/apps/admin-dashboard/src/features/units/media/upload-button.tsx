import type { Schemas } from "@bs/api-client";
import { Alert, Button } from "@bs/ui";
import { useRef } from "react";
import { useErrorText } from "@/shared/use-error-text";
import { useUploadMedia } from "./use-upload-media";

type Props = { unitId: string; kind: Schemas["UnitMediaKind"]; label: string };

const accepted: Record<Schemas["UnitMediaKind"], string> = {
  Image: "image/jpeg,image/png,image/webp",
  FloorPlan: "image/jpeg,image/png,image/webp,application/pdf",
};

export function UploadButton({ unitId, kind, label }: Props) {
  const input = useRef<HTMLInputElement>(null);
  const errorText = useErrorText();
  const upload = useUploadMedia(unitId);
  return (
    <>
      <input
        ref={input}
        type="file"
        hidden
        aria-label={label}
        accept={accepted[kind]}
        onChange={(e) => {
          const file = e.target.files?.[0];
          e.target.value = "";
          if (file) upload.mutate({ kind, file });
        }}
      />
      <Button variant="secondary" icon="upload" busy={upload.isPending} onClick={() => input.current?.click()}>
        {label}
      </Button>
      {upload.isError && <Alert>{errorText(upload.error)}</Alert>}
    </>
  );
}
