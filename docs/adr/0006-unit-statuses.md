# 6. Unit statuses and occupancy

**Status:** accepted, December 2026

## Decision

A unit has four statuses, because one would mix separate questions:

| Status | Question | Values |
|---|---|---|
| Physical | Is it fit for use? | CoreAndShell, UnderFitOut, Ready, UnderMaintenance |
| Availability | Is it free? | Unavailable, Available, Reserved, Occupied |
| Commercial | Where is the deal? | NotOffered, Offered, UnderNegotiation, Leased |
| Publication | Is it public? | Draft, Published, Unpublished |

These always hold, in the domain and as database constraints:

- Available, Reserved or Occupied needs Ready.
- Occupied needs Leased. A Leased unit is never Available.
- Published needs Available and Offered. A unit that stops meeting this is unpublished at once.

**Occupancy rate** is occupied units divided by all units, by count. With no units there is no rate, rather than 0%.

Counting units, not area, was confirmed by the project owner on 28 December 2026. Area is stored, so an area-based measure
can be added beside it later.
