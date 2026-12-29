"use client";

import type { Schemas } from "@bs/api-client";
import { createContext, useContext, type ReactNode } from "react";

export type CurrentUser = Schemas["MeResponse"];

const CurrentUserContext = createContext<CurrentUser | null>(null);

export const CurrentUserProvider = ({ user, children }: { user: CurrentUser; children: ReactNode }) => (
  <CurrentUserContext value={user}>{children}</CurrentUserContext>
);

export function useCurrentUser() {
  const user = useContext(CurrentUserContext);
  if (!user) throw new Error("useCurrentUser must be used inside CurrentUserProvider");
  return user;
}

/** Whether the user may do this somewhere. Decides what to show; what is allowed is decided by the API. */
export const usePermission = (permission: string) => useCurrentUser().permissions.includes(permission);

/** Answers whether the user may do this in a given company or branch: roles can differ from one to another. */
export function usePermissionIn(permission: string) {
  const { permissionsEverywhere, organizationPermissions } = useCurrentUser();
  return (organizationId: string) => permissionsEverywhere.includes(permission) || organizationPermissions.some((x) => x.organizationId === organizationId && x.permissions.includes(permission));
}
