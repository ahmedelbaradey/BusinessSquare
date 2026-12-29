import type { Schemas } from "@bs/api-client";
import { Badge, type Tone } from "@bs/ui";
import { useText } from "@/shared/use-text";

const tones: Record<Schemas["UnitLabel"], Tone> = {
  Available: "good",
  NotReady: "neutral",
  Blocked: "warning",
  OffMarket: "neutral",
  Reserved: "warning",
  Occupied: "strong",
};

/** The one word for a unit, which the server derives from its statuses. Used wherever a unit is shown, so pages never differ. */
export function UnitLabel({ value }: { value: Schemas["UnitLabel"] }) {
  const t = useText();
  return <Badge tone={tones[value]}>{t(`unitLabel.${value}`)}</Badge>;
}
