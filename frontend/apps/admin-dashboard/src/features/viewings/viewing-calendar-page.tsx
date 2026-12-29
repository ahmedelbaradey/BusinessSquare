"use client";

import { egyptDay } from "@bs/localization";
import { Card } from "@bs/ui";
import { FilterSelect } from "@/shared/filter-select";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { employeesIn } from "./employees-in";
import { useViewings } from "./use-viewings";
import { ViewingDay } from "./viewing-day";
import { sectionOf, type ViewingScope } from "./viewing-scope";
import { isDay, weekOf } from "./week";
import { WeekPicker } from "./week-picker";

/** A week of viewings, day by day. */
export function ViewingCalendarPage({ scope }: { scope: ViewingScope }) {
  const t = useText();
  const filters = useUrlFilters();
  const today = egyptDay(Date.now());
  const day = isDay(filters.get("day")) ? filters.get("day") : today;
  const employee = filters.get("employee");
  const week = weekOf(day);
  return (
    <>
      <SectionHeader section={sectionOf[scope]} subtitle={t(scope === "all" ? "viewings.subtitle" : "myViewings.subtitle")} />
      <Card>
        <QueryView query={useViewings(scope, week[0]!, week[6]!)}>
          {(viewings) => (
            <>
              <div className="week-tools">
                <WeekPicker day={day} onChange={(x) => filters.update("day", x)} />
                {scope === "all" && <FilterSelect label={t("leads.employee")} icon="users" value={employee} options={employeesIn(viewings, employee, t("viewings.chosenEmployee"))} onChange={(x) => filters.update("employee", x)} />}
              </div>
              {week.map((x) => (
                <ViewingDay key={x} scope={scope} day={x} isToday={x === today} viewings={viewings.filter((v) => egyptDay(v.startsAt) === x && (!employee || v.employeeId === employee))} />
              ))}
            </>
          )}
        </QueryView>
      </Card>
    </>
  );
}
