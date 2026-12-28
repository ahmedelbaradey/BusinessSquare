import { EditOwnerPage } from "@/features/owners/edit-owner-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditOwnerPage id={(await params).id} />;
}
