import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card, Meter } from "@bs/ui";
import { useText } from "@/shared/use-text";

export function OccupancyCard({ summary }: { summary: Schemas["DashboardSummary"] }) {
  const t = useText();
  const { format } = useLocale();
  const rate = summary.occupancyRate;
  return (
    <Card icon="percent" title={t("dashboard.occupancyRate")}>
      {rate === null ? (
        <p>{t("dashboard.noUnitsYet")}</p>
      ) : (
        <div className="occupancy">
          <strong data-testid="occupancy-rate">{format.percent(rate)}</strong>
          <Meter value={rate} label={t("dashboard.occupancyRate")} />
          <p>{t("dashboard.occupancyExplained", { occupied: summary.occupiedUnits, total: summary.totalUnits })}</p>
        </div>
      )}
    </Card>
  );
}
