import type { Schemas } from "@bs/api-client";
import { Button } from "@bs/ui";
import { RolePicker } from "@/features/roles/role-picker";
import { useText } from "@/shared/use-text";

type Props = {
  name: string;
  /** Every role there is. */
  roles: Schemas["RoleDto"][];
  value: string[];
  onChange: (value: string[]) => void;
  onRemove: () => void;
  error?: string;
};

/** The roles somebody holds in one company or branch. */
export function RolesInPlace({ name, roles, value, onChange, onRemove, error }: Props) {
  const t = useText();
  return (
    <div className="role-place">
      <RolePicker label={name} roles={roles} inOrganization value={value} onChange={onChange} error={error} />
      <Button variant="quiet" icon="close" onClick={onRemove}>
        {t("users.removePlace", { name })}
      </Button>
    </div>
  );
}
