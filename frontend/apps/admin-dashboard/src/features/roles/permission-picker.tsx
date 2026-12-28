import { CheckboxGroup } from "@bs/ui";
import type { MessageKey } from "@/messages";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { groupPermissions } from "./group-permissions";
import { actionNames, moduleNames } from "./permission-names";
import { superAdmin } from "./use-role-name";
import { useRoles } from "./use-roles";

type Props = { value: string[]; onChange: (value: string[]) => void };

export function PermissionPicker({ value, onChange }: Props) {
  const t = useText();
  const nameIn = (names: Record<string, MessageKey>, name: string) => (names[name] ? t(names[name]) : name);
  return (
    <QueryView query={useRoles()}>
      {/* The super admin always holds every permission there is, which makes that role the catalogue. */}
      {(roles) =>
        groupPermissions(roles.find((x) => x.name === superAdmin)?.permissions ?? []).map(({ module, permissions }) => (
          <CheckboxGroup
            key={module}
            label={nameIn(moduleNames, module)}
            options={permissions.map((x) => ({ value: x, label: nameIn(actionNames, x.slice(module.length + 1)) }))}
            value={value}
            onChange={onChange}
          />
        ))
      }
    </QueryView>
  );
}
