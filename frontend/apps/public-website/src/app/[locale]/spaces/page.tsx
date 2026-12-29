import { toLocale } from "@bs/localization";
import type { Metadata } from "next";
import { filtersFrom, type SearchParams } from "@/features/spaces/filters";
import { SpaceListPage } from "@/features/spaces/space-list-page";
import { textFor } from "@/shared/text";

type Props = { params: Promise<{ locale: string }>; searchParams: Promise<SearchParams> };

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  return { title: textFor(toLocale((await params).locale))("spaces.title") };
}

export default async function Page({ params, searchParams }: Props) {
  return <SpaceListPage locale={toLocale((await params).locale)} filters={filtersFrom(await searchParams)} />;
}
