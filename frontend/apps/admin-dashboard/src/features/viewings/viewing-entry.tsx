import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import Link from "next/link";
import { useText } from "@/shared/use-text";
import { ViewingBadge } from "./viewing-badge";
import { viewingPath, type ViewingScope } from "./viewing-scope";

/** One viewing in the calendar. */
export function ViewingEntry({ scope, viewing }: { scope: ViewingScope; viewing: Schemas["ViewingDto"] }) {
  const t = useText();
  const { format } = useLocale();
  return (
    <li className="viewing-entry">
      <strong>{format.time(viewing.startsAt)}</strong>
      <div>
        <Link href={viewingPath(scope, viewing.id)}><bdi>{viewing.visitorName}</bdi></Link>
        <p>
          <bdi>{viewing.unitCode}</bdi>{t("common.listSeparator")}{format.text(viewing.property)}
        </p>
        <p>{viewing.employeeName && <bdi>{viewing.employeeName}</bdi>}</p>
      </div>
      <ViewingBadge viewing={viewing} />
    </li>
  );
}
