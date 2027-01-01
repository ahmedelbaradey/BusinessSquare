"use client";

import { useState } from "react";
import { RequestReceived } from "@/features/visitor-form/request-received";
import { useText } from "@/shared/use-text";
import { SpaceRequestForm } from "./space-request-form";

/** The form, and after sending it the reference. */
export function SpaceRequest({ cities }: { cities: string[] }) {
  const t = useText();
  const [reference, setReference] = useState<string>();
  return reference ? <RequestReceived next={t("spaceRequest.weWillCall")} reference={reference} /> : <SpaceRequestForm cities={cities} onReceived={setReference} />;
}
