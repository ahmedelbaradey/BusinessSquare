import { EditUnitPage } from "@/features/units/edit-unit-page";

export default async function Page({ params }: { params: Promise<{ id: string }> }) {
  return <EditUnitPage id={(await params).id} />;
}
