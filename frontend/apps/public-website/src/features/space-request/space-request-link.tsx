import type { Locale } from "@bs/localization";
import { LinkButton } from "@/shared/link-button";
import { textFor } from "@/shared/text";

/** What the website wants most of a company that looks for space. */
export const SpaceRequestLink = ({ locale }: { locale: Locale }) => (
  <LinkButton variant="call" href={`/${locale}/space-request`}>
    {textFor(locale)("spaceRequest.title")}
  </LinkButton>
);
