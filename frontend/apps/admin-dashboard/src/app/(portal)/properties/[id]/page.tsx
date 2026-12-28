import { PropertyDetailsPage } from "@/features/properties/property-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <PropertyDetailsPage id={(await params).id} />;
}
