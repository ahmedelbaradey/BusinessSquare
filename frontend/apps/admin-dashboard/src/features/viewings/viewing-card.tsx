import type { Schemas } from "@bs/api-client";
import { usePermission } from "@bs/auth/client";
import { egyptDay, useLocale } from "@bs/localization";
import { Card, DetailsList } from "@bs/ui";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { ViewingActions } from "./viewing-actions";
import { ViewingBadge } from "./viewing-badge";
import type { ViewingScope } from "./viewing-scope";

/** When, where and by whom. */
export function ViewingCard({ scope, viewing }: { scope: ViewingScope; viewing: Schemas["ViewingDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const canChange = usePermission(scope === "all" ? permissions.viewings.manage : permissions.viewings.manageOwn);
  return (
    <Card icon="calendar" title={t("viewings.viewing")}>
      <div>
        <ViewingBadge viewing={viewing} />
      </div>
      <DetailsList
        items={[
          { label: t("viewings.when"), value: `${format.day(egyptDay(viewing.startsAt))}${t("common.listSeparator")}${format.time(viewing.startsAt)}` },
          { label: t("viewings.employee"), value: viewing.employeeName && <bdi>{viewing.employeeName}</bdi> },
          { label: t("viewings.unit"), value: <bdi>{viewing.unitCode}</bdi> },
          { label: t("units.property"), value: format.text(viewing.property) },
        ]}
      />
      {canChange && viewing.status === "Confirmed" && <ViewingActions scope={scope} viewing={viewing} />}
    </Card>
  );
}
