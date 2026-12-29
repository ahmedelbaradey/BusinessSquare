const dayMs = 86_400_000;

export const isDay = (text: string) => /^\d{4}-\d{2}-\d{2}$/.test(text) && !Number.isNaN(Date.parse(text));

export const addDays = (day: string, count: number) => new Date(Date.parse(day) + count * dayMs).toISOString().slice(0, 10);

/** The seven days around this one, from Saturday to Friday, as weeks go in Egypt. */
export function weekOf(day: string) {
  const sinceSaturday = (new Date(day).getUTCDay() + 1) % 7;
  return Array.from({ length: 7 }, (_, index) => addDays(day, index - sinceSaturday));
}
