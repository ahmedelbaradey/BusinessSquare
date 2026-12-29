import { LeadDetailsPage } from "@/features/leads/lead-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <LeadDetailsPage id={(await params).id} />;
}
