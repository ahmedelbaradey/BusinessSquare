import type { Schemas } from "@bs/api-client";
import type { Tone } from "@bs/ui";

export const physicalTone: Record<Schemas["PhysicalStatus"], Tone> = { AwaitingInspection: "neutral", Ready: "good", UnderMaintenance: "warning" };
export const availabilityTone: Record<Schemas["AvailabilityStatus"], Tone> = { Open: "good", Blocked: "warning", OffMarket: "neutral" };
export const commercialTone: Record<Schemas["CommercialStatus"], Tone> = { Vacant: "good", Reserved: "warning", Signed: "info", Occupied: "strong" };
export const publicationTone: Record<Schemas["PublicationStatus"], Tone> = { Hidden: "neutral", Published: "good" };
