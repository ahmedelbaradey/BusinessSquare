/** The values the API accepts, in the order they are offered. */
export const unitTypes = ["ServicedOffice", "PrivateOffice", "MeetingRoom", "DayOffice"] as const;
export const physicalStatuses = ["CoreAndShell", "UnderFitOut", "Ready", "UnderMaintenance"] as const;
export const availabilityStatuses = ["Unavailable", "Available", "Reserved", "Occupied"] as const;
export const commercialStatuses = ["NotOffered", "Offered", "UnderNegotiation", "Leased"] as const;
export const publicationStatuses = ["Draft", "Published", "Unpublished"] as const;
