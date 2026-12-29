import type { Schemas } from "@bs/api-client";
import type { Query } from "@tanstack/react-query";

const lookAgainMs = 3000;

/** Sending happens in the background, so an open page looks again until there is nothing left to send. */
export const whileWaiting = (query: Query<Schemas["LeadDto"]>) => (query.state.data?.nextTryAt ? lookAgainMs : false);
