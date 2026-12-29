import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { Alert } from "@bs/ui";
import { useState } from "react";
import { useOrganizationOptions } from "@/features/organizations/use-organization-options";
import { RolePicker } from "@/features/roles/role-picker";
import { useRoles } from "@/features/roles/use-roles";
import { QueryView } from "@/shared/query-view";
import { SearchableSelect } from "@/shared/searchable-select";
import { useText } from "@/shared/use-text";
import { RolesInPlace } from "./roles-in-place";

type Place = Schemas["RolesInOrganization"];
export type RoleChoice = { roles: string[]; organizationRoles: Place[] };

type Props = {
  value: RoleChoice;
  onChange: (value: RoleChoice) => void;
  /** What the user holds now, for the names of the places. */
  held?: Schemas["OrganizationRolesDto"][];
  errorOf: (field: "roles" | `organizationRoles.${number}.roles`) => string | undefined;
};

/** Which roles somebody holds, and in which companies and branches. */
export function RoleFields({ value, onChange, held = [], errorOf }: Props) {
  const t = useText();
  const { format } = useLocale();
  const [names, setNames] = useState<Record<string, string>>(() => Object.fromEntries(held.map((x) => [x.organizationId, format.text(x.organizationName)])));
  const { roles, organizationRoles: places } = value;
  const setPlaces = (organizationRoles: Place[]) => onChange({ roles, organizationRoles });
  const add = (organizationId: string, name: string) => {
    if (!organizationId || places.some((x) => x.organizationId === organizationId)) return;
    setNames({ ...names, [organizationId]: name });
    setPlaces([...places, { organizationId, roles: [] }]);
  };
  return (
    <QueryView query={useRoles()}>
      {(available) => (
        <div className="stack">
          {errorOf("roles") && <Alert>{t("users.roleRequired")}</Alert>}
          <section className="stack" aria-label={t("users.places")}>
            <div>
              <strong>{t("users.places")}</strong>
              <p className="field-hint">{t("users.placesHint")}</p>
            </div>
            {places.map((place, index) => (
              <RolesInPlace
                key={place.organizationId}
                name={names[place.organizationId] ?? "—"}
                roles={available}
                value={place.roles}
                onChange={(chosen) => setPlaces(places.map((x) => (x === place ? { ...x, roles: chosen } : x)))}
                onRemove={() => setPlaces(places.filter((x) => x !== place))}
                error={errorOf(`organizationRoles.${index}.roles`)}
              />
            ))}
            <SearchableSelect label={t("users.addPlace")} value="" onChange={add} useOptions={useOrganizationOptions} />
          </section>
          <RolePicker
            label={t("users.otherAccess")}
            hint={t("users.otherAccessHint")}
            roles={available}
            inOrganization={false}
            value={roles}
            onChange={(chosen) => onChange({ roles: chosen, organizationRoles: places })}
          />
        </div>
      )}
    </QueryView>
  );
}
