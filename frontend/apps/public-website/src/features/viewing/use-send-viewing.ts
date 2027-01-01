import { createApiClient, unwrap } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useVisitorForm } from "@/features/visitor-form/use-visitor-form";
import { readViewingAnswers } from "./answers";

export function useSendViewing(unitId: string, onReceived: (reference: string) => void) {
  const { locale } = useLocale();
  return useVisitorForm({
    read: readViewingAnswers,
    send: (body) => unwrap(createApiClient(locale).POST("/api/v1/public/viewing-requests", { body: { ...body, unitId } })),
    onReceived,
  });
}
