import { EditUserPage } from "@/features/users/edit-user-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditUserPage id={(await params).id} />;
}
