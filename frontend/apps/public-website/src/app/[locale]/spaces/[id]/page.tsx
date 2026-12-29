import { toLocale } from "@bs/localization";
import type { Metadata } from "next";
import { findSpace } from "@/features/spaces/find-space";
import { SpacePage } from "@/features/spaces/space-page";
import { spaceTitle } from "@/features/spaces/space-title";
import { TakenSpacePage } from "@/features/spaces/taken-space-page";
import { textFor } from "@/shared/text";

type Props = { params: Promise<{ locale: string; id: string }> };

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  const { id, ...rest } = await params;
  const locale = toLocale(rest.locale);
  const space = await findSpace(locale, id);
  return space ? { title: spaceTitle(locale, space) } : { title: textFor(locale)("taken.title"), robots: { index: false } };
}

export default async function Page({ params }: Props) {
  const { id, ...rest } = await params;
  const locale = toLocale(rest.locale);
  const space = await findSpace(locale, id);
  return space ? <SpacePage locale={locale} space={space} /> : <TakenSpacePage locale={locale} id={id} />;
}
