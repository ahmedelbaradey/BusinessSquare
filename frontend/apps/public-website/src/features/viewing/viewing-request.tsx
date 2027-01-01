"use client";

import { useState } from "react";
import { RequestReceived } from "@/features/visitor-form/request-received";
import { useText } from "@/shared/use-text";
import { ViewingForm } from "./viewing-form";

/** The form, and after sending it the reference. */
export function ViewingRequest({ unitId }: { unitId: string }) {
  const t = useText();
  const [reference, setReference] = useState<string>();
  return reference ? <RequestReceived next={t("viewing.weWillCall")} reference={reference} /> : <ViewingForm unitId={unitId} onReceived={setReference} />;
}
