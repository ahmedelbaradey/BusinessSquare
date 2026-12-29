import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Card, Meter } from "@bs/ui";
import { useText } from "@/shared/use-text";

/** Occupancy goes by area. The number of units stands beside it, because one large unit can hide many empty small ones. */
export function OccupancyCard({ occupancy }: { occupancy: Schemas["OccupancyFigures"] }) {
  const t = useText();
  const { format } = useLocale();
  const { rate, occupiedAreaSqm, lettableAreaSqm, occupiedUnits, lettableUnits } = occupancy;
  return (
    <Card icon="percent" title={t("dashboard.occupancyRate")}>
      {rate === null ? (
        <p>{t("dashboard.noUnitsYet")}</p>
      ) : (
        <div className="occupancy">
          <strong data-testid="occupancy-rate">{format.percent(rate)}</strong>
          <Meter value={rate} label={t("dashboard.occupancyRate")} />
          <p>{t("dashboard.occupiedArea", { occupied: format.number(occupiedAreaSqm), total: format.number(lettableAreaSqm) })}</p>
          <p>{t("dashboard.occupancyExplained", { occupied: format.number(occupiedUnits), total: format.number(lettableUnits) })}</p>
        </div>
      )}
      <p className="field-hint">{t("dashboard.occupancyCounts")}</p>
    </Card>
  );
}
