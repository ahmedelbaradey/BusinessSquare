import type { Locale } from "@bs/localization";
import { EmptyState } from "@bs/ui";
import { SpaceRequestLink } from "@/features/space-request/space-request-link";
import { textFor } from "@/shared/text";

export const NoSpacesYet = ({ locale }: { locale: Locale }) => (
  <EmptyState title={textFor(locale)("home.noSpaces")} icon="building">
    <SpaceRequestLink locale={locale} />
  </EmptyState>
);
