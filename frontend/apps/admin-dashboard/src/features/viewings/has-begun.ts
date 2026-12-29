import type { Schemas } from "@bs/api-client";

export const hasBegun = (viewing: Schemas["ViewingDto"]) => Date.parse(viewing.startsAt) <= Date.now();
