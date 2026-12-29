"use client";

import { Card } from "@bs/ui";
import { PagedTable } from "@/shared/paged-table";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { useLeadColumns } from "./use-lead-columns";
import { useMyLeads } from "./use-my-leads";

export function MyLeadListPage() {
  const t = useText();
  const filters = useUrlFilters();
  const columns = useLeadColumns("/my-leads");
  const query = useMyLeads({ page: filters.page, search: filters.get("search") });
  return (
    <>
      <SectionHeader section="myLeads" subtitle={t("myLeads.subtitle")} />
      <Card>
        <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
        <QueryView query={query}>
          {(data) => <PagedTable caption={t("nav.myLeads")} data={data} rowKey={(x) => x.id} onPage={(x) => filters.update("page", String(x))} columns={columns} />}
        </QueryView>
      </Card>
    </>
  );
}
