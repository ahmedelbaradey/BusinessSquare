import { createTranslator, type Locale } from "@bs/localization";
import { messagesFor } from "@/messages";

/** For pages rendered on the server. Interactive parts use useText. */
export const textFor = (locale: Locale) => createTranslator(messagesFor(locale));

export type Text = ReturnType<typeof textFor>;
