import { useMemo } from "react";
import { useText } from "./use-text";

const toNumber = (value: unknown) => (value === "" || value === null || value === undefined ? null : Number(value));
const toText = (value: unknown) => (typeof value === "string" && value.trim() !== "" ? value.trim() : null);

/** Form rules that give instant feedback. The API validates everything again. */
export function useRules() {
  const t = useText();
  return useMemo(() => {
    const required = t("form.required");
    const maxLength = (value: number) => ({ value, message: t("form.tooLong", { max: value }) });
    const range = (min: number, max: number) => (value: unknown) =>
      value === null || (Number(value) >= min && Number(value) <= max) || t("form.outOfRange", { min, max });
    return {
      text: (max: number) => ({ required, maxLength: maxLength(max), validate: (v: string) => v.trim() !== "" || required }),
      optionalText: (max: number) => ({ maxLength: maxLength(max), setValueAs: toText }),
      code: { required, maxLength: maxLength(30), pattern: { value: /^[A-Za-z0-9-]+$/, message: t("form.code") } },
      choice: { required },
      /** How strong it must be is up to the API. */
      password: { required, maxLength: maxLength(200) },
      number: (min: number, max: number) => ({ required, setValueAs: toNumber, validate: range(min, max) }),
      optionalNumber: (min: number, max: number) => ({ setValueAs: toNumber, validate: range(min, max) }),
      date: { required },
      optionalDate: { setValueAs: toText },
    };
  }, [t]);
}
