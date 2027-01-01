import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { textFor } from "@/shared/text";
import { SpaceRow } from "./space-row";

type Props = { locale: Locale; spaces: Schemas["PublicUnitListItemDto"][] };

export const LargeSpaces = ({ locale, spaces }: Props) =>
  spaces.length === 0 ? null : (
    <section className="space-section">
      <h2>{textFor(locale)("spaces.large")}</h2>
      <ul className="space-rows">
        {spaces.map((x) => (
          <SpaceRow key={x.id} locale={locale} space={x} />
        ))}
      </ul>
    </section>
  );
