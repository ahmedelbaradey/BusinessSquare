export type Messages = Record<string, string>;

/** Looks a message up and fills in its {placeholders}. */
export const createTranslator =
  <T extends Messages>(messages: T) =>
  (key: keyof T & string, values: Record<string, string | number> = {}) =>
    messages[key]!.replace(/\{(\w+)\}/g, (match, name: string) => String(values[name] ?? match));

export type Translator<T extends Messages> = ReturnType<typeof createTranslator<T>>;
