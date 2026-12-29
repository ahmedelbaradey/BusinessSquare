import type { Locale } from "@bs/localization";
import { textFor } from "@/shared/text";
import { listSimilarSpaces } from "./list-similar-spaces";
import { SpaceSection } from "./space-section";

export const SimilarSpaces = async ({ locale, id }: { locale: Locale; id: string }) => (
  <SpaceSection locale={locale} title={textFor(locale)("space.similar")} spaces={await listSimilarSpaces(locale, id)} />
);
