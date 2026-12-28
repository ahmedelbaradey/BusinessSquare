"use client";

import { CurrentUserProvider } from "@bs/auth/client";
import Link from "next/link";
import type { ReactNode } from "react";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { LanguageSwitch } from "./language-switch";
import { Navigation } from "./navigation";
import { SignOutButton } from "./sign-out-button";
import { useMe } from "./use-me";

/** Everything behind the sign-in page: waits until it is known who the user is. */
export function PortalShell({ children }: { children: ReactNode }) {
  const t = useText();
  return (
    <QueryView query={useMe()}>
      {(me) => (
        <CurrentUserProvider user={me}>
          <div className="shell">
            <div className="sidebar">
              <span className="brand">{t("app.name")}</span>
              <Navigation />
            </div>
            <div>
              <div className="topbar">
                <Link href="/account">{me.fullName}</Link>
                <LanguageSwitch />
                <SignOutButton />
              </div>
              <main className="content stack">{children}</main>
            </div>
          </div>
        </CurrentUserProvider>
      )}
    </QueryView>
  );
}
