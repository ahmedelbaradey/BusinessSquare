"use client";

import { Card } from "@bs/ui";
import { FilterSelect } from "@/shared/filter-select";
import { PagedTable } from "@/shared/paged-table";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { DeliveryBadge } from "./delivery-badge";
import { LeadEmployee } from "./lead-employee";
import { useLeadColumns } from "./use-lead-columns";
import { useLeads } from "./use-leads";

const deliveries = ["Waiting", "NeedsContactChoice", "Delivered"] as const;
const assignments = ["yes", "no"] as const;

export function LeadListPage() {
  const t = useText();
  const filters = useUrlFilters();
  const assigned = filters.oneOf("assigned", assignments);
  const delivery = filters.oneOf("sync", deliveries);
  const columns = useLeadColumns("/leads");
  const query = useLeads({ page: filters.page, search: filters.get("search"), assigned: assigned && assigned === "yes", delivery });
  return (
    <>
      <SectionHeader section="leads" subtitle={t("leads.subtitle")} />
      <Card>
        <div className="filters">
          <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
          <FilterSelect
            label={t("leads.employee")}
            icon="users"
            value={assigned ?? ""}
            options={assignments.map((x) => ({ value: x, label: t(x === "yes" ? "leads.assigned" : "leads.notAssigned") }))}
            onChange={(x) => filters.update("assigned", x)}
          />
          <FilterSelect
            label={t("leads.sync")}
            icon="sync"
            value={delivery ?? ""}
            options={deliveries.map((x) => ({ value: x, label: t(`leadDelivery.${x}`) }))}
            onChange={(x) => filters.update("sync", x)}
          />
        </div>
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.leads")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                ...columns,
                { header: t("leads.employee"), icon: "users", cell: (x) => <LeadEmployee lead={x} /> },
                { header: t("leads.sync"), icon: "sync", cell: (x) => <DeliveryBadge status={x.delivery} /> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
