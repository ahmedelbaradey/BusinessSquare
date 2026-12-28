import { EditOrganizationPage } from "@/features/organizations/edit-organization-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditOrganizationPage id={(await params).id} />;
}
