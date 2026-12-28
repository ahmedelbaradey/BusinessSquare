import { EditPropertyPage } from "@/features/properties/edit-property-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditPropertyPage id={(await params).id} />;
}
