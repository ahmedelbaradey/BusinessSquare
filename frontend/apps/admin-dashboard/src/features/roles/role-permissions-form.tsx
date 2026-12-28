import type { Schemas } from "@bs/api-client";
import { Card } from "@bs/ui";
import { useRouter } from "next/navigation";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { PermissionPicker } from "./permission-picker";
import { useSetPermissions } from "./use-set-permissions";

export function RolePermissionsForm({ role }: { role: Schemas["RoleDto"] }) {
  const router = useRouter();
  const save = useSetPermissions(role.id);
  const leave = () => router.push("/roles");
  const form = useApiForm<Schemas["SetPermissionsRequest"]>({ permissions: role.permissions }, async (values) => {
    await save.mutateAsync(values);
    leave();
  });
  return (
    <Card>
      <form className="stack" onSubmit={form.submit} noValidate>
        <PermissionPicker value={form.watch("permissions")} onChange={(x) => form.setValue("permissions", x)} />
        <FormActions error={form.formError} busy={form.busy} onCancel={leave} />
      </form>
    </Card>
  );
}
