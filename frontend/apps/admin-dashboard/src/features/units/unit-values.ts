/** The values the API accepts, in the order they are offered. */
export const unitTypes = ["ServicedOffice", "PrivateOffice", "MeetingRoom", "DayOffice"] as const;
export const deliveryLevels = ["CoreAndShell", "FullyFinished", "Furnished", "Serviced"] as const;
export const physicalStatuses = ["AwaitingInspection", "Ready", "UnderMaintenance"] as const;
export const availabilityStatuses = ["Open", "Blocked", "OffMarket"] as const;
export const commercialStatuses = ["Vacant", "Reserved", "Signed", "Occupied"] as const;
export const publicationStatuses = ["Hidden", "Published"] as const;
