"use client";

import { CurrentUserProvider } from "@bs/auth/client";
import { Icon } from "@bs/ui";
import Link from "next/link";
import type { ReactNode } from "react";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { BrandLogo } from "./brand-logo";
import { LanguageSwitch } from "./language-switch";
import { Navigation } from "./navigation";
import { PhoneNavigation } from "./phone-navigation";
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
              <BrandLogo color="white" />
              <Navigation />
            </div>
            <div className="page">
              <header className="topbar">
                <span className="product">{t("app.product")}</span>
                <Link className="account-link" href="/account">
                  <Icon name="user" />
                  <span>{me.fullName}</span>
                </Link>
                <LanguageSwitch />
                <div className="desktop-only">
                  <SignOutButton />
                </div>
              </header>
              <main className="content stack">{children}</main>
            </div>
            <PhoneNavigation />
          </div>
        </CurrentUserProvider>
      )}
    </QueryView>
  );
}
