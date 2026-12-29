import type { ReactNode } from "react";

/** Each tone has its own marker shape as well as its own color. */
export type Tone = "neutral" | "info" | "good" | "warning" | "strong";

export const Badge = ({ tone = "neutral", children }: { tone?: Tone; children: ReactNode }) => <span className={`badge ${tone}`}>{children}</span>;
