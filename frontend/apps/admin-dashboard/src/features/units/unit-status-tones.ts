import type { Schemas } from "@bs/api-client";
import type { Tone } from "@bs/ui";

export const physicalTone: Record<Schemas["PhysicalStatus"], Tone> = { CoreAndShell: "neutral", UnderFitOut: "warning", Ready: "good", UnderMaintenance: "warning" };
export const availabilityTone: Record<Schemas["AvailabilityStatus"], Tone> = { Unavailable: "neutral", Available: "good", Reserved: "warning", Occupied: "strong" };
export const commercialTone: Record<Schemas["CommercialStatus"], Tone> = { NotOffered: "neutral", Offered: "info", UnderNegotiation: "warning", Leased: "strong" };
export const publicationTone: Record<Schemas["PublicationStatus"], Tone> = { Draft: "neutral", Published: "good", Unpublished: "neutral" };
