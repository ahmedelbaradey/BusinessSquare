import { MyLeadDetailsPage } from "@/features/leads/my-lead-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <MyLeadDetailsPage id={(await params).id} />;
}
