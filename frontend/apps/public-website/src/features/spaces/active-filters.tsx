import type { Locale } from "@bs/localization";
import { Icon } from "@bs/ui";
import Link from "next/link";
import { textFor } from "@/shared/text";
import { searchFor, type Filters } from "./filters";

/** The filters in use, each of which can be taken away. */
export function ActiveFilters({ locale, filters }: { locale: Locale; filters: Filters }) {
  const t = textFor(locale);
  const { city, type, area } = filters;
  const active = [
    { name: "city", label: city },
    { name: "type", label: type && t(`unitType.${type}`) },
    { name: "area", label: area && t(`area.${area}`) },
  ].filter((x) => x.label);
  if (active.length === 0) return null;
  return (
    <ul className="chips" aria-label={t("filter.active")}>
      {active.map((x) => (
        <li key={x.name}>
          <Link className="chip" href={`/${locale}/spaces${searchFor({ ...filters, page: 1, [x.name]: undefined })}`} scroll={false}>
            <span className="visually-hidden">{t("filter.remove")}</span> {x.label}
            <Icon name="close" />
          </Link>
        </li>
      ))}
    </ul>
  );
}
