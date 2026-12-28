"use client";

import { useLocale } from "@bs/localization";
import { Card, PageHeader, StatTile } from "@bs/ui";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { OccupancyCard } from "./occupancy-card";
import { useDashboardSummary } from "./use-dashboard-summary";

const tiles = ["totalProperties", "totalBuildings", "totalUnits", "availableUnits", "occupiedUnits"] as const;

export function DashboardPage() {
  const t = useText();
  const { format } = useLocale();
  return (
    <>
      <PageHeader title={t("nav.dashboard")} subtitle={t("dashboard.subtitle")} />
      <QueryView query={useDashboardSummary()}>
        {(summary) => (
          <>
            <OccupancyCard summary={summary} />
            <Card title={t("dashboard.portfolio")}>
              <dl className="stats">
                {tiles.map((x) => (
                  <StatTile key={x} label={t(`dashboard.${x}`)} value={format.number(summary[x])} />
                ))}
              </dl>
            </Card>
          </>
        )}
      </QueryView>
    </>
  );
}
