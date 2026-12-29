"use client";

import { ErrorState } from "@bs/ui";
import { useRouter } from "next/navigation";
import { startTransition } from "react";
import { useText } from "@/shared/use-text";

export default function PageError({ reset }: { reset: () => void }) {
  const t = useText();
  const router = useRouter();
  const retry = () =>
    startTransition(() => {
      router.refresh();
      reset();
    });
  return (
    <div className="page">
      <h1>{t("error.title")}</h1>
      <ErrorState message={t("error.text")} retryLabel={t("error.retry")} onRetry={retry} />
    </div>
  );
}
