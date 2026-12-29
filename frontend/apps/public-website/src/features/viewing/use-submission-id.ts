import { useRef } from "react";

/** Sending the same answers again, after a double click or a lost connection, is still one request. Changed answers are a new one. */
export function useSubmissionId() {
  const last = useRef({ content: "", id: "" });
  return (content: string) => {
    if (last.current.content !== content) last.current = { content, id: crypto.randomUUID() };
    return last.current.id;
  };
}
