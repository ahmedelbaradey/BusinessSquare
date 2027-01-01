import { toLocale } from "@bs/localization";
import type { Metadata } from "next";
import { SpaceRequest } from "@/features/space-request/space-request";
import { listCities } from "@/features/spaces/list-cities";
import { textFor } from "@/shared/text";

type Props = { params: Promise<{ locale: string }> };

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  return { title: textFor(toLocale((await params).locale))("spaceRequest.title") };
}

export default async function Page({ params }: Props) {
  return (
    <div className="page narrow">
      <SpaceRequest cities={await listCities(toLocale((await params).locale))} />
    </div>
  );
}
