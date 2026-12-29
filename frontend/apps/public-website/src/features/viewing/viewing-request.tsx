"use client";

import { useState } from "react";
import { ViewingForm } from "./viewing-form";
import { ViewingReceived } from "./viewing-received";

/** The form, and after sending it the reference. */
export function ViewingRequest({ unitId }: { unitId: string }) {
  const [reference, setReference] = useState<string>();
  return reference ? <ViewingReceived reference={reference} /> : <ViewingForm unitId={unitId} onReceived={setReference} />;
}
