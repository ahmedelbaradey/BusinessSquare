import { Icon } from "@bs/ui";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { useText } from "@/shared/use-text";
import { searchFor, type Filters } from "./filters";

type Props = { filters: Filters; onRemove: (name: keyof Filters) => void };

/** The filters in use, each of which can be taken away. */
export function ActiveFilters({ filters, onRemove }: Props) {
  const t = useText();
  const pathname = usePathname();
  const { city, type, level, area } = filters;
  const all = [
    { name: "city", label: city },
    { name: "type", label: type && t(`unitType.${type}`) },
    { name: "level", label: level && t(`deliveryLevel.${level}`) },
    { name: "area", label: area && t(`area.${area}`) },
  ] as const;
  const inUse = all.filter((x) => x.label);
  if (inUse.length === 0) return null;
  return (
    <ul className="chips" aria-label={t("filter.active")}>
      {inUse.map((x) => (
        <li key={x.name}>
          <Link
            className="chip"
            href={pathname + searchFor({ ...filters, page: 1, [x.name]: undefined })}
            onNavigate={(event) => {
              event.preventDefault();
              onRemove(x.name);
            }}
          >
            <span className="visually-hidden">{t("filter.remove")}</span> {x.label}
            <Icon name="close" />
          </Link>
        </li>
      ))}
    </ul>
  );
}
