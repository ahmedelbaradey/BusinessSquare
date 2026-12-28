import { Icon } from "@bs/ui";
import Link from "next/link";
import { useText } from "@/shared/use-text";
import type { useVisibleSections } from "./use-visible-sections";

type Props = { section: ReturnType<typeof useVisibleSections>[number]; onClick?: () => void };

export function SectionLink({ section, onClick }: Props) {
  const t = useText();
  return (
    <Link href={section.href} aria-current={section.isCurrent ? "page" : undefined} onClick={onClick}>
      <Icon name={section.icon} />
      {t(section.text)}
    </Link>
  );
}
