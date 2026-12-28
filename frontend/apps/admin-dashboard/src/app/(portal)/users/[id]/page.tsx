import { UserDetailsPage } from "@/features/users/user-details-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <UserDetailsPage id={(await params).id} />;
}
