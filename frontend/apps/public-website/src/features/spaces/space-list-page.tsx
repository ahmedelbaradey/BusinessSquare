import type { Locale } from "@bs/localization";
import { EmptyState } from "@bs/ui";
import { LinkButton } from "@/shared/link-button";
import { textFor } from "@/shared/text";
import { ActiveFilters } from "./active-filters";
import type { Filters } from "./filters";
import { listCities } from "./list-cities";
import { listSpaces } from "./list-spaces";
import { PageLinks } from "./page-links";
import { SpaceFilters } from "./space-filters";
import { SpaceSection } from "./space-section";

export async function SpaceListPage({ locale, filters }: { locale: Locale; filters: Filters }) {
  const t = textFor(locale);
  const [spaces, cities] = await Promise.all([listSpaces(locale, filters), listCities(locale)]);
  return (
    <div className="page">
      <header>
        <h1>{t("spaces.title")}</h1>
        <p role="status">{t("spaces.count", { count: spaces.totalCount })}</p>
      </header>
      <SpaceFilters filters={filters} cities={cities} />
      <ActiveFilters locale={locale} filters={filters} />
      {spaces.items.length === 0 && (
        <EmptyState title={t("spaces.none")}>
          <LinkButton href={`/${locale}/spaces`}>{t("filter.clear")}</LinkButton>
        </EmptyState>
      )}
      <SpaceSection locale={locale} title={t("spaces.large")} spaces={spaces.items.filter((x) => x.isLarge)} />
      <SpaceSection locale={locale} title={t("spaces.small")} spaces={spaces.items.filter((x) => !x.isLarge)} />
      <PageLinks locale={locale} filters={filters} totalPages={spaces.totalPages ?? 1} />
    </div>
  );
}
