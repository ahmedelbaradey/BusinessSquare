"use client";

import { usePermission } from "@bs/auth/client";
import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { DashboardPage } from "@/features/dashboard/dashboard-page";
import { permissions } from "@/shared/permissions";
import { useVisibleSections } from "./use-visible-sections";

/** The dashboard, or for somebody who may not open it, the first page they may. */
export function HomePage() {
  const router = useRouter();
  const canSeeDashboard = usePermission(permissions.dashboard.view);
  const first = useVisibleSections()[0]?.href;
  const elsewhere = canSeeDashboard ? undefined : first;
  useEffect(() => {
    if (elsewhere) router.replace(elsewhere);
  }, [elsewhere, router]);
  return elsewhere ? null : <DashboardPage />;
}
