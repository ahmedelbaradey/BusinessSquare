"use client";

import { PageHeader } from "@bs/ui";
import { useRouter } from "next/navigation";
import { useText } from "@/shared/use-text";
import { useCreateUser } from "./use-create-user";
import { UserForm } from "./user-form";

export function CreateUserPage() {
  const t = useText();
  const router = useRouter();
  const create = useCreateUser();
  return (
    <>
      <PageHeader title={t("users.create")} />
      <UserForm onCancel={() => router.push("/users")} onSave={async (values) => router.push(`/users/${await create.mutateAsync(values)}`)} />
    </>
  );
}
