import { Suspense, type ReactNode } from "react";
import { PortalShell } from "@/features/session/portal-shell";

export default function PortalLayout({ children }: { children: ReactNode }) {
  return (
    <Suspense>
      <PortalShell>{children}</PortalShell>
    </Suspense>
  );
}
