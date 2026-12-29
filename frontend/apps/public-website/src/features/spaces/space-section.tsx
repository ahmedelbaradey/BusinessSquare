import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { SpaceCard } from "./space-card";

type Props = { locale: Locale; title: string; spaces: Schemas["PublicUnitListItemDto"][] };

/** Nothing at all when there are no spaces to show under the title. */
export const SpaceSection = ({ locale, title, spaces }: Props) =>
  spaces.length === 0 ? null : (
    <section className="space-section">
      <h2>{title}</h2>
      <ul className="space-cards">
        {spaces.map((x) => (
          <SpaceCard key={x.id} locale={locale} space={x} />
        ))}
      </ul>
    </section>
  );
