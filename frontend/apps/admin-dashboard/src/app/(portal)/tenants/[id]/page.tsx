import { TenantDetailsPage } from "@/features/tenants/tenant-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <TenantDetailsPage id={(await params).id} />;
}
