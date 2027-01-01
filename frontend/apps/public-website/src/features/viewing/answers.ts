import type { Schemas } from "@bs/api-client";
import { answerReader } from "@/features/visitor-form/answer-reader";

type Request = Schemas["RequestViewingCommand"];

export function readViewingAnswers(data: FormData) {
  const { text, optional, number } = answerReader(data);
  return {
    name: text("name"),
    phone: text("phone"),
    email: optional("email"),
    company: optional("company"),
    contactBy: text("contactBy") as Request["contactBy"],
    teamSize: number("teamSize"),
    moveInDate: optional("moveInDate"),
    notes: optional("notes"),
  };
}
