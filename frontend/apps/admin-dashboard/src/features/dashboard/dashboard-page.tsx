"use client";

import { useLocale } from "@bs/localization";
import { StatTile } from "@bs/ui";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { OccupancyCard } from "./occupancy-card";
import { useDashboardSummary } from "./use-dashboard-summary";

const tiles = [
  { name: "totalUnits", icon: "door" },
  { name: "availableUnits", icon: "check" },
  { name: "occupiedUnits", icon: "users" },
  { name: "totalProperties", icon: "building" },
  { name: "totalBuildings", icon: "floor" },
] as const;

export function DashboardPage() {
  const t = useText();
  const { format } = useLocale();
  return (
    <>
      <SectionHeader section="dashboard" subtitle={t("dashboard.subtitle")} />
      <QueryView query={useDashboardSummary()}>
        {(summary) => (
          <>
            <dl className="stats">
              {tiles.map((x) => (
                <StatTile key={x.name} label={t(`dashboard.${x.name}`)} icon={x.icon} value={format.number(summary[x.name])} />
              ))}
            </dl>
            <OccupancyCard occupancy={summary.occupancy} />
          </>
        )}
      </QueryView>
    </>
  );
}
