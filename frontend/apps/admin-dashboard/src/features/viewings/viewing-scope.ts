import { sections } from "@/shared/sections";

/** Everybody's viewings where one may see them, or only one's own. The API has separate addresses for the two. */
export type ViewingScope = "all" | "mine";

export const sectionOf = { all: "viewings", mine: "myViewings" } as const;

export const viewingPath = (scope: ViewingScope, id: string) => `${sections[sectionOf[scope]].href}/${id}`;
