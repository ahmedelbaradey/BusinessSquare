import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { textFor } from "@/shared/text";
import { Fact } from "./fact";

/** Nothing for a space from before they were asked for. */
export function DeliveryLevels({ locale, levels }: { locale: Locale; levels: Schemas["DeliveryLevel"][] }) {
  const t = textFor(locale);
  return levels.length === 0 ? null : <Fact icon="key">{levels.map((x) => t(`deliveryLevel.${x}`)).join(t("list.separator"))}</Fact>;
}
