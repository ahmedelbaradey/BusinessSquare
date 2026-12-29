import type { Schemas } from "@bs/api-client";
import { Badge, type Tone } from "@bs/ui";
import { useText } from "@/shared/use-text";

const tones: Record<Schemas["DeliveryStatus"], Tone> = { Waiting: "neutral", NeedsContactChoice: "warning", Delivered: "good" };

export function DeliveryBadge({ status }: { status: Schemas["DeliveryStatus"] }) {
  const t = useText();
  return <Badge tone={tones[status]}>{t(`leadDelivery.${status}`)}</Badge>;
}
