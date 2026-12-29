/** The values the API accepts, in the order they are offered. */
export const agreementTypes = ["Management", "Lease", "RevenueSharing", "Fill"] as const;
export const agreementCoverages = ["Property", "Building", "Floor", "Unit"] as const;
export const agreementStatuses = ["Draft", "Active", "Terminated"] as const;
