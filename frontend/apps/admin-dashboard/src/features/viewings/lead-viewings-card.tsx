import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card } from "@bs/ui";
import Link from "next/link";
import type { ReactNode } from "react";
import { DialogButton } from "@/shared/dialog-button";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { useLeadViewings } from "./use-lead-viewings";
import { ViewingBadge } from "./viewing-badge";
import { viewingPath, type ViewingScope } from "./viewing-scope";

type Props = {
  scope: ViewingScope;
  lead: Pick<Schemas["LeadDto"], "id" | "unitId">;
  /** Left out for somebody who may only look. */
  planForm?: (close: () => void) => ReactNode;
};

/** The viewings of a request, and a way to plan one while none is planned and there is a unit to see. */
export function LeadViewingsCard({ scope, lead, planForm }: Props) {
  const t = useText();
  const { format } = useLocale();
  return (
    <Card icon="calendar" title={t("nav.viewings")}>
      <QueryView query={useLeadViewings(scope, lead.id)}>
        {(viewings) => (
          <>
            {viewings.length === 0 && <p>{t(lead.unitId ? "viewings.noneYet" : "viewings.unitNeeded")}</p>}
            {viewings.map((x) => (
              <div key={x.id} className="status-row">
                <Link href={viewingPath(scope, x.id)}>{format.dateTime(x.startsAt)}</Link>
                <ViewingBadge viewing={x} />
              </div>
            ))}
            {planForm && lead.unitId && !viewings.some((x) => x.status === "Confirmed") && (
              <div className="actions">
                <DialogButton icon="calendar" variant="primary" label={t("viewings.plan")}>
                  {planForm}
                </DialogButton>
              </div>
            )}
          </>
        )}
      </QueryView>
    </Card>
  );
}
