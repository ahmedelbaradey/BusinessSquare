import type { Schemas } from "@bs/api-client";
import { createFormatter, type Locale } from "@bs/localization";
import { textFor } from "@/shared/text";
import { Fact } from "./fact";

export const SpacePlace = ({ locale, property }: { locale: Locale; property: Schemas["PublicUnitListItemDto"]["property"] }) =>
  property && (
    <Fact icon="map">
      {createFormatter(locale).text(property.name)}
      {textFor(locale)("list.separator")}
      <bdi>{property.city}</bdi>
    </Fact>
  );
