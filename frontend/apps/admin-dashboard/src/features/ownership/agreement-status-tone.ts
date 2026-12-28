import type { Schemas } from "@bs/api-client";
import type { Tone } from "@bs/ui";

export const agreementStatusTone: Record<Schemas["AgreementStatus"], Tone> = { Draft: "warning", Active: "good", Terminated: "neutral" };
