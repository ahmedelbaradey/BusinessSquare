import { EditTenantPage } from "@/features/tenants/edit-tenant-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditTenantPage id={(await params).id} />;
}
