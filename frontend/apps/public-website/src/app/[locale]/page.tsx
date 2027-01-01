import { toLocale } from "@bs/localization";
import { HomePage } from "@/features/home/home-page";

export default async function Page({ params }: { params: Promise<{ locale: string }> }) {
  return <HomePage locale={toLocale((await params).locale)} />;
}
