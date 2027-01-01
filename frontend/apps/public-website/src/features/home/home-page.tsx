import type { Locale } from "@bs/localization";
import { listCities } from "@/features/spaces/list-cities";
import { SpaceSection } from "@/features/spaces/space-section";
import { textFor } from "@/shared/text";
import { FirstScreen } from "./first-screen";
import { LargeSpaces } from "./large-spaces";
import { listHomeSpaces } from "./list-home-spaces";
import { NoSpacesYet } from "./no-spaces-yet";
import { SearchPanel } from "./search-panel";

export async function HomePage({ locale }: { locale: Locale }) {
  const [large, small, cities] = await Promise.all([listHomeSpaces(locale, true), listHomeSpaces(locale, false), listCities(locale)]);
  return (
    <>
      <FirstScreen locale={locale} />
      <SearchPanel locale={locale} cities={cities} space={[...large, ...small].find((x) => x.photoId)} />
      <div className="page">
        <LargeSpaces locale={locale} spaces={large} />
        <SpaceSection locale={locale} title={textFor(locale)("spaces.small")} spaces={small} />
        {large.length + small.length === 0 && <NoSpacesYet locale={locale} />}
      </div>
    </>
  );
}
