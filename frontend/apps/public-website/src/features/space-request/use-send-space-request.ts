import { createApiClient, unwrap } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useVisitorForm } from "@/features/visitor-form/use-visitor-form";
import { readSpaceAnswers } from "./answers";

export function useSendSpaceRequest(onReceived: (reference: string) => void) {
  const { locale } = useLocale();
  return useVisitorForm({
    read: readSpaceAnswers,
    send: (body) => unwrap(createApiClient(locale).POST("/api/v1/public/space-requests", { body })),
    onReceived,
  });
}
