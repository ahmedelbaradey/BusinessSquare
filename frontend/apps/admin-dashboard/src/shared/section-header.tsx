import { Breadcrumbs, PageHeader } from "@bs/ui";
import Link from "next/link";
import type { ReactNode } from "react";
import { sections, type SectionName } from "./sections";
import { useText } from "./use-text";

type Props = { section: SectionName; title?: ReactNode; subtitle?: ReactNode; actions?: ReactNode };

/** The heading of a section's list or, with a title of its own, of a page below it with the way back. */
export function SectionHeader({ section, title, subtitle, actions }: Props) {
  const t = useText();
  const { href, text, icon } = sections[section];
  return (
    <>
      {title && <Breadcrumbs label={t("nav.breadcrumbs")} parent={<Link href={href}>{t(text)}</Link>} current={title} />}
      <PageHeader icon={icon} title={title ?? t(text)} subtitle={subtitle} actions={actions} />
    </>
  );
}
