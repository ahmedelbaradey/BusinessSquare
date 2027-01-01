/** What was typed, in the types the API wants. An empty answer is no answer. */
export function answerReader(data: FormData) {
  const text = (name: string) => String(data.get(name) ?? "").trim();
  const optional = (name: string) => text(name) || null;
  return { text, optional, number: (name: string) => (text(name) ? Number(text(name)) : null) };
}
