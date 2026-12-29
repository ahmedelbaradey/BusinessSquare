import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Badge } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { ViewingEntry } from "./viewing-entry";
import type { ViewingScope } from "./viewing-scope";

type Props = { scope: ViewingScope; day: string; isToday: boolean; viewings: Schemas["ViewingDto"][] };

/** One day of the calendar. */
export function ViewingDay({ scope, day, isToday, viewings }: Props) {
  const t = useText();
  const { format } = useLocale();
  return (
    <section className="viewing-day">
      <h2>
        {format.day(day)}
        {isToday && <Badge tone="strong">{t("viewings.today")}</Badge>}
      </h2>
      {viewings.length === 0 ? (
        <p className="nothing">{t("viewings.noneThisDay")}</p>
      ) : (
        <ul>
          {viewings.map((x) => (
            <ViewingEntry key={x.id} scope={scope} viewing={x} />
          ))}
        </ul>
      )}
    </section>
  );
}
