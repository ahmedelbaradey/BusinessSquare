import { EditRolePage } from "@/features/roles/edit-role-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditRolePage id={(await params).id} />;
}
