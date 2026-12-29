# 6. Unit statuses and occupancy

**Status:** accepted, December 2026. The values were replaced by those of the kit on 29 December 2026.

## Decision

A unit has four statuses, because one would mix separate questions (R08):

| Status | Question | Values | Changed by |
|---|---|---|---|
| Physical | What condition is it in? | AwaitingInspection, Ready, UnderMaintenance | Operations Manager |
| Availability | Do we want to let it? | Open, Blocked, OffMarket | Branch or Leasing Manager |
| Commercial | Does someone have it? | Vacant, Reserved, Signed (before the handover), Occupied | Branch or Leasing Manager, until offers and contracts do |
| Publication | Is it on the website? | Hidden, Published | Branch or Leasing Manager |

People see one label, which `UnitLabels` derives from the first three. "Available" means ready, open and vacant. A signed unit
reads "Reserved" until the handover (R78).

These always hold, in the domain and, except for the image, as database constraints:

- Only a vacant unit can be blocked or off the market. Only an open one can be reserved.
- A blocked unit has a reason and an end date (R10). When the date passes the unit stays blocked until someone opens it.
- A published unit is ready, open and vacant and has an image (R01). One that stops meeting this is hidden at once, and only a
  person publishes it again.

A unit that is vacated waits for an inspection. It cannot be handed over before it is ready.

**Occupancy rate** is occupied units divided by all units, by count. With no units there is no rate, rather than 0%. On
29 December 2026 the project owner chose to measure by area instead (R30), which replaces this in the next change.

## Not there yet

- The statuses only a Fill owner sets (leased or paused by owner, and leased) come with the Fill agreements.
- R01 also asks for a price choice, and lets a unit with a known free date be published. Both wait for prices and contracts.

## Existing data

The `UnitStatuses` migration maps the old values. Nobody recorded why a unit was unavailable, so those become off the market, not
blocked. Published units without an image are hidden.
