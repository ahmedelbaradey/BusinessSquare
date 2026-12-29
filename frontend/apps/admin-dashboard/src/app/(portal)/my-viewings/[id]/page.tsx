import { ViewingDetailsPage } from "@/features/viewings/viewing-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <ViewingDetailsPage scope="mine" id={(await params).id} />;
}
