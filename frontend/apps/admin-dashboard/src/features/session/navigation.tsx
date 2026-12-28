import { useText } from "@/shared/use-text";
import { SectionLink } from "./section-link";
import { useVisibleSections } from "./use-visible-sections";

/** The menu at the side of the page. Phones show PhoneNavigation instead. */
export function Navigation() {
  const t = useText();
  return (
    <nav aria-label={t("nav.main")}>
      {useVisibleSections().map((x) => (
        <SectionLink key={x.href} section={x} />
      ))}
    </nav>
  );
}
