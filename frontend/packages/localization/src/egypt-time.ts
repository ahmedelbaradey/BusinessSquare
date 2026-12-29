const inEgypt = new Intl.DateTimeFormat("en-CA", {
  timeZone: "Africa/Cairo", hourCycle: "h23", year: "numeric", month: "2-digit", day: "2-digit", hour: "2-digit", minute: "2-digit",
});

/** What clock and calendar show in Egypt at that moment, as "2027-02-01T10:00", wherever the reader is. */
export function egyptClock(instant: string | number) {
  const part = Object.fromEntries(inEgypt.formatToParts(new Date(instant)).map((x) => [x.type, x.value]));
  return `${part.year}-${part.month}-${part.day}T${part.hour}:${part.minute}`;
}

export const egyptDay = (instant: string | number) => egyptClock(instant).slice(0, 10);

/** The moment when the clock in Egypt shows "2027-02-01T10:00". */
export function egyptInstant(clock: string) {
  const asUtc = Date.parse(`${clock}Z`);
  const ahead = (at: number) => Date.parse(`${egyptClock(at)}Z`) - at;
  // Asked twice, because the first guess can fall on the other side of a change of the clocks.
  return new Date(asUtc - ahead(asUtc - ahead(asUtc))).toISOString();
}
