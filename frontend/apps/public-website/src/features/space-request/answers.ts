import type { Schemas } from "@bs/api-client";
import { answerReader } from "@/features/visitor-form/answer-reader";

type Request = Schemas["RequestSpaceCommand"];

export function readSpaceAnswers(data: FormData) {
  const { text, optional, number } = answerReader(data);
  return {
    areaSqm: number("areaSqm"),
    city: optional("city"),
    teamSize: number("teamSize"),
    deliveryLevel: optional("deliveryLevel") as Request["deliveryLevel"],
    moveInDate: optional("moveInDate"),
    name: text("name"),
    phone: text("phone"),
    company: optional("company"),
  };
}
