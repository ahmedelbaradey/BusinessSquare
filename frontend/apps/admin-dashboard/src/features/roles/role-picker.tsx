import type { Schemas } from "@bs/api-client";
import { CheckboxGroup } from "@bs/ui";
import { useRoleName } from "./use-role-name";

type Props = {
  label: string;
  hint?: string;
  /** Every role there is. */
  roles: Schemas["RoleDto"][];
  /** Offers the roles held in a company or branch, or those that belong to neither. */
  inOrganization: boolean;
  value: string[];
  onChange: (value: string[]) => void;
  error?: string;
};

export function RolePicker({ label, hint, roles, inOrganization, value, onChange, error }: Props) {
  const roleName = useRoleName();
  return (
    <CheckboxGroup
      label={label}
      hint={hint}
      options={roles.filter((x) => x.needsOrganization === inOrganization).map((x) => ({ value: x.name, label: roleName(x.name) }))}
      value={value}
      onChange={onChange}
      error={error}
      required={inOrganization}
    />
  );
}
