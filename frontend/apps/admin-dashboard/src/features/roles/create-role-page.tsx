"use client";

import type { Schemas } from "@bs/api-client";
import { Card, Field, Input } from "@bs/ui";
import { useRouter } from "next/navigation";
import { FormActions } from "@/shared/form-actions";
import { SectionHeader } from "@/shared/section-header";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { PermissionPicker } from "./permission-picker";
import { useCreateRole } from "./use-create-role";

export function CreateRolePage() {
  const t = useText();
  const rules = useRules();
  const router = useRouter();
  const create = useCreateRole();
  const leave = () => router.push("/roles");
  const form = useApiForm<Schemas["CreateRoleCommand"]>({ name: "", permissions: [] }, async (values) => {
    await create.mutateAsync(values);
    leave();
  });
  return (
    <>
      <SectionHeader section="roles" title={t("roles.create")} />
      <Card>
        <form className="stack" onSubmit={form.submit} noValidate>
          <Field label={t("form.name")} error={form.errorOf("name")} required>
            <Input {...form.register("name", rules.text(100))} />
          </Field>
          <PermissionPicker value={form.watch("permissions")} onChange={(x) => form.setValue("permissions", x)} />
          <FormActions error={form.formError} busy={form.busy} onCancel={leave} />
        </form>
      </Card>
    </>
  );
}
