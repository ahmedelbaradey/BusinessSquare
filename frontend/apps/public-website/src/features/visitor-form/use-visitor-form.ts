import { ApiError } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useEffect, useRef, useState, type FormEvent } from "react";
import { rememberedCampaign } from "@/features/campaign/campaign";
import { useText } from "@/shared/use-text";
import { useSubmissionId } from "./use-submission-id";

const none = { utmSource: null, utmMedium: null, utmCampaign: null };
type Circumstances = { [campaign in keyof typeof none]: string | null } & { submissionId: string; language: string; page: string };

type Options<Answers> = {
  read: (data: FormData) => Answers;
  /** Gives back the reference. */
  send: (body: Answers & Circumstances) => Promise<string>;
  onReceived: (reference: string) => void;
};

/** Sends a form without leaving the page, so nothing that was typed is ever lost. */
export function useVisitorForm<Answers extends object>({ read, send, onReceived }: Options<Answers>) {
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
    const answers = read(new FormData(event.currentTarget));
    setBusy(true);
    setError(null);
    try {
      onReceived(await send({ ...none, ...rememberedCampaign(), ...answers, submissionId: submissionId(JSON.stringify(answers)), language: locale, page: window.location.pathname }));
    } catch (reason) {
      setError(reason);
    } finally {
      setBusy(false);
    }
  };

  const problemText = () => {
    if (error === null) return null;
    if (fields.length > 0) return t("form.checkFields");
    return (error instanceof ApiError && error.message) || t("form.failed");
  };

  return { form, submit, busy, problem: problemText(), errorOf: (name: keyof Answers) => fields.find((x) => x.field === name)?.message };
}
