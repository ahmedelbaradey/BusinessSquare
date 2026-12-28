import { CheckboxGroup } from "@bs/ui";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { useRoleName } from "./use-role-name";
import { useRoles } from "./use-roles";

type Props = { value: string[]; onChange: (value: string[]) => void; error?: string };

export function RolePicker({ value, onChange, error }: Props) {
  const t = useText();
  const roleName = useRoleName();
  return (
    <QueryView query={useRoles()}>
      {(roles) => (
        <CheckboxGroup
          label={t("users.roles")}
          options={roles.map((x) => ({ value: x.name, label: roleName(x.name) }))}
          value={value}
          onChange={onChange}
          error={error}
          required
        />
      )}
    </QueryView>
  );
}
