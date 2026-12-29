"use client";

import { useRouter } from "next/navigation";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUpdateUser } from "./use-update-user";
import { useUser } from "./use-user";
import { UserForm } from "./user-form";

export function EditUserPage({ id }: { id: string }) {
  const t = useText();
  const router = useRouter();
  const update = useUpdateUser(id);
  const leave = () => router.push(`/users/${id}`);
  return (
    <>
      <SectionHeader section="users" title={t("users.edit")} />
      <QueryView query={useUser(id)}>
        {(user) => (
          <UserForm
            existing={user}
            onCancel={leave}
            onSave={async ({ fullName, phoneNumber, preferredLanguage }) => {
              await update.mutateAsync({ fullName, phoneNumber, preferredLanguage });
              leave();
            }}
          />
        )}
      </QueryView>
    </>
  );
}
