import type { Schemas } from "@bs/api-client";

type Request = Schemas["RequestViewingCommand"];
export type Answers = Omit<Request, "submissionId" | "unitId" | "language" | "page" | "utmSource" | "utmMedium" | "utmCampaign">;

/** What was typed, in the types the API wants. An empty answer is no answer. */
export function answersFrom(data: FormData): Answers {
  const text = (name: string) => String(data.get(name) ?? "").trim();
  const optional = (name: string) => text(name) || null;
  return {
    name: text("name"),
    phone: text("phone"),
    email: optional("email"),
    company: optional("company"),
    contactBy: text("contactBy") as Request["contactBy"],
    teamSize: text("teamSize") ? Number(text("teamSize")) : null,
    moveInDate: optional("moveInDate"),
    notes: optional("notes"),
  };
}
