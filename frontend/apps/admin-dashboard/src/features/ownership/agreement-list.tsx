import { useLocale } from "@bs/localization";
import { Card } from "@bs/ui";
import Link from "next/link";
import { FilterPanel } from "@/shared/filter-panel";
import { FilterSelect } from "@/shared/filter-select";
import { PagedTable } from "@/shared/paged-table";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { useText } from "@/shared/use-text";
import type { useUrlFilters } from "@/shared/use-url-filters";
import { agreementStatuses, agreementTypes } from "./agreement-values";
import { useAgreementColumns } from "./use-agreement-columns";
import { useSearchAgreements } from "./use-search-agreements";

/** The agreements of every property. Each leads to the property it belongs to, where it is changed. */
export function AgreementList({ filters }: { filters: ReturnType<typeof useUrlFilters> }) {
  const t = useText();
  const { format } = useLocale();
  const columns = useAgreementColumns();
  const [type, status] = [filters.oneOf("type", agreementTypes), filters.oneOf("status", agreementStatuses)];
  return (
    <Card icon="file" title={t("agreements.all")}>
      <FilterPanel>
        <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
        <FilterSelect icon="unit" label={t("form.type")} value={type ?? ""} options={agreementTypes.map((x) => ({ value: x, label: t(`agreementType.${x}`) }))} onChange={(x) => filters.update("type", x)} />
        <FilterSelect icon="flag" label={t("common.status")} value={status ?? ""} options={agreementStatuses.map((x) => ({ value: x, label: t(`agreementStatus.${x}`) }))} onChange={(x) => filters.update("status", x)} />
      </FilterPanel>
      <QueryView query={useSearchAgreements({ page: filters.page, search: filters.get("search"), type, status })}>
        {(data) => (
          <PagedTable
            caption={t("agreements.all")}
            data={data}
            rowKey={(x) => x.id}
            onPage={(x) => filters.update("page", String(x))}
            columns={[
              { header: t("agreements.reference"), icon: "hash", cell: (x) => <Link href={`/agreements?property=${x.propertyId}`}><bdi>{x.referenceNumber}</bdi></Link> },
              { header: t("units.property"), icon: "building", cell: (x) => format.text(x.propertyName) },
              ...columns,
            ]}
          />
        )}
      </QueryView>
    </Card>
  );
}
