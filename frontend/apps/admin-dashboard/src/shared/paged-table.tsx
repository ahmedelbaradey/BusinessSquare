import { DataTable, EmptyState, Pagination, type Column } from "@bs/ui";
import { useText } from "./use-text";

type Page<T> = { items: T[]; page: number; totalCount: number; totalPages?: number };
type Props<T> = { caption: string; data: Page<T>; columns: Column<T>[]; rowKey: (row: T) => string; onPage: (page: number) => void };

export function PagedTable<T>({ caption, data, columns, rowKey, onPage }: Props<T>) {
  const t = useText();
  if (data.totalCount === 0) return <EmptyState title={t("common.nothingFound")} />;
  const totalPages = data.totalPages ?? 1;
  return (
    <>
      <DataTable caption={caption} columns={columns} rows={data.items} rowKey={rowKey} />
      <Pagination
        page={data.page}
        totalPages={totalPages}
        onChange={onPage}
        labels={{
          previous: t("common.previous"),
          next: t("common.next"),
          summary: t("common.pageSummary", { page: data.page, pages: totalPages, count: data.totalCount }),
        }}
      />
    </>
  );
}
