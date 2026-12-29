import { toLocale } from "@bs/localization";
import type { Metadata } from "next";
import { redirect } from "next/navigation";
import { findSpace } from "@/features/spaces/find-space";
import { ViewingPage } from "@/features/viewing/viewing-page";
import { textFor } from "@/shared/text";

type Props = { params: Promise<{ locale: string; id: string }> };

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  return { title: textFor(toLocale((await params).locale))("viewing.title"), robots: { index: false } };
}

export default async function Page({ params }: Props) {
  const { id, ...rest } = await params;
  const locale = toLocale(rest.locale);
  const space = await findSpace(locale, id);
  if (!space) redirect(`/${locale}/spaces/${id}`); // Taken in the meantime. That page says so and offers others.
  return <ViewingPage locale={locale} space={space} />;
}
