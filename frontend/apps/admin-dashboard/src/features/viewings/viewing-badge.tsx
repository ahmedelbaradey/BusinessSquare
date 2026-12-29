import type { Schemas } from "@bs/api-client";
import { Badge, type Tone } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { hasBegun } from "./has-begun";
import type { ViewingOutcome } from "./viewing-outcome";

const outcomeTones: Record<ViewingOutcome, Tone> = { Interested: "good", NotSuitable: "neutral", DidNotAttend: "warning" };

/** How a viewing stands: what came of it, or that somebody still has to say so. */
export function ViewingBadge({ viewing }: { viewing: Schemas["ViewingDto"] }) {
  const t = useText();
  if (viewing.outcome) return <Badge tone={outcomeTones[viewing.outcome]}>{t(`viewingOutcome.${viewing.outcome}`)}</Badge>;
  if (viewing.status === "Cancelled") return <Badge>{t("viewingStatus.Cancelled")}</Badge>;
  return hasBegun(viewing) ? <Badge tone="warning">{t("viewings.outcomeMissing")}</Badge> : <Badge tone="info">{t("viewingStatus.Confirmed")}</Badge>;
}
