import type { Schemas } from "@bs/api-client";

/** What the ownership cards need to know of a property. Finance has this much without being allowed to open the property. */
export type OperatedProperty = Pick<Schemas["PropertyNameDto"], "id" | "operatorOrganizationId">;
