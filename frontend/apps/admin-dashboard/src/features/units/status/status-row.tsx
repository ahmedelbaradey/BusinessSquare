import { Badge, Button, type Tone } from "@bs/ui";
import type { ReactNode } from "react";
import { useText } from "@/shared/use-text";

type Move = { key: string; label: string; run: () => void };
type Props = { label: string; value: string; tone: Tone; moves: Move[]; busy: boolean; note?: string | null; children?: ReactNode };

/** One of a unit's statuses and the steps it can take next. Children are steps that need more than one click. */
export function StatusRow({ label, value, tone, moves, busy, note, children }: Props) {
  const t = useText();
  return (
    <div className="status-row" role="group" aria-label={label}>
      <div>
        <span>{label}</span>
        <Badge tone={tone}>{value}</Badge>
        {note && <span className="field-hint">{note}</span>}
      </div>
      <div className="actions">
        {moves.map((x) => (
          <Button key={x.key} variant="secondary" disabled={busy} onClick={x.run}>
            {t("units.changeTo", { status: x.label })}
          </Button>
        ))}
        {children}
      </div>
    </div>
  );
}
