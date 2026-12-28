import { Badge, Button, type Tone } from "@bs/ui";
import { useText } from "@/shared/use-text";

type Move = { key: string; label: string; run: () => void };
type Props = { label: string; value: string; tone: Tone; moves: Move[]; busy: boolean };

/** One of a unit's statuses and the steps it can take next. */
export function StatusRow({ label, value, tone, moves, busy }: Props) {
  const t = useText();
  return (
    <div className="status-row" role="group" aria-label={label}>
      <div>
        <span>{label}</span>
        <Badge tone={tone}>{value}</Badge>
      </div>
      <div className="actions">
        {moves.map((x) => (
          <Button key={x.key} variant="secondary" disabled={busy} onClick={x.run}>
            {t("units.changeTo", { status: x.label })}
          </Button>
        ))}
      </div>
    </div>
  );
}
