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
  leadId: string;
  /** Left out for somebody who may only look. */
  planForm?: (close: () => void) => ReactNode;
};

/** The viewings of a request, and a way to plan one while none is planned. */
export function LeadViewingsCard({ scope, leadId, planForm }: Props) {
  const t = useText();
  const { format } = useLocale();
  return (
    <Card icon="calendar" title={t("nav.viewings")}>
      <QueryView query={useLeadViewings(scope, leadId)}>
        {(viewings) => (
          <>
            {viewings.length === 0 && <p>{t("viewings.noneYet")}</p>}
            {viewings.map((x) => (
              <div key={x.id} className="status-row">
                <Link href={viewingPath(scope, x.id)}>{format.dateTime(x.startsAt)}</Link>
                <ViewingBadge viewing={x} />
              </div>
            ))}
            {planForm && !viewings.some((x) => x.status === "Confirmed") && (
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
