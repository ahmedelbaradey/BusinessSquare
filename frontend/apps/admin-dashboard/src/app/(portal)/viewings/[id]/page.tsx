import { ViewingDetailsPage } from "@/features/viewings/viewing-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <ViewingDetailsPage scope="all" id={(await params).id} />;
}
