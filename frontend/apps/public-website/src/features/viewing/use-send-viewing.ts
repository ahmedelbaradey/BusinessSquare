import { ApiError, createApiClient, unwrap } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useEffect, useRef, useState, type FormEvent } from "react";
import { rememberedCampaign } from "@/features/campaign/campaign";
import { useText } from "@/shared/use-text";
import { answersFrom, type Answers } from "./answers";
import { useSubmissionId } from "./use-submission-id";

const none = { utmSource: null, utmMedium: null, utmCampaign: null };

/** Sends the form without leaving the page, so nothing that was typed is ever lost. */
export function useSendViewing(unitId: string, onReceived: (reference: string) => void) {
  const t = useText();
  const { locale } = useLocale();
  const submissionId = useSubmissionId();
  const form = useRef<HTMLFormElement>(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<unknown>(null);
  const fields = error instanceof ApiError ? error.fields : [];

  useEffect(() => form.current?.querySelector<HTMLElement>("[aria-invalid=true]")?.focus(), [error]);

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const answers = answersFrom(new FormData(event.currentTarget));
    setBusy(true);
    setError(null);
    try {
      const body = { ...none, ...rememberedCampaign(), ...answers, unitId, submissionId: submissionId(JSON.stringify(answers)), language: locale, page: window.location.pathname };
      onReceived(await unwrap(createApiClient(locale).POST("/api/v1/public/viewing-requests", { body })));
    } catch (reason) {
      setError(reason);
    } finally {
      setBusy(false);
    }
  };

  const problemText = () => {
    if (error === null) return null;
    if (fields.length > 0) return t("viewing.checkFields");
    return (error instanceof ApiError && error.message) || t("viewing.failed");
  };

  return { form, submit, busy, problem: problemText(), errorOf: (name: keyof Answers) => fields.find((x) => x.field === name)?.message };
}
