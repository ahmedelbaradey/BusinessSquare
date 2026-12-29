import type { Schemas } from "@bs/api-client";

/** The employees who appear in these viewings, for a filter. Whoever is chosen stays in it, also in a week without them. */
export function employeesIn(viewings: Schemas["ViewingDto"][], chosen: string, chosenLabel: string) {
  const names = new Map(chosen ? [[chosen, chosenLabel]] : []);
  for (const x of viewings) names.set(x.employeeId, x.employeeName ?? x.employeeId);
  return [...names].map(([value, label]) => ({ value, label })).sort((a, b) => a.label.localeCompare(b.label));
}
