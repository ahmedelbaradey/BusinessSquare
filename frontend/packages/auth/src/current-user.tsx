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

/** Decides what to show. What is allowed is decided by the API. */
export const usePermission = (permission: string) => useCurrentUser().permissions.includes(permission);
