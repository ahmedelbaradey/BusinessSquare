import type { Locale } from "@bs/localization";
import { textFor } from "@/shared/text";
import { LinkButton } from "@/shared/link-button";
import { searchFor, type Filters } from "./filters";

type Props = { locale: Locale; filters: Filters; totalPages: number };

export function PageLinks({ locale, filters, totalPages }: Props) {
  const t = textFor(locale);
  const { page } = filters;
  if (totalPages <= 1) return null;
  const summary = t("list.page", { page, pages: totalPages });
  const to = (next: number) => `/${locale}/spaces${searchFor({ ...filters, page: next })}`;
  return (
    <nav className="pagination" aria-label={summary}>
      <span>{summary}</span>
      <div className="actions">
        {page > 1 && <LinkButton variant="secondary" href={to(page - 1)}>{t("list.previous")}</LinkButton>}
        {page < totalPages && <LinkButton variant="secondary" href={to(page + 1)}>{t("list.next")}</LinkButton>}
      </div>
    </nav>
  );
}
