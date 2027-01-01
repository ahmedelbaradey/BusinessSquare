# 15. Space requests and delivery levels

**Status:** accepted, 1 January 2027

## Context

A large company often finds no suitable unit on the website and describes what it needs instead (R55, W1). The client also wants
one unit to offer several delivery levels (W15), where the kit had one for each unit (R40).

## Decision

- A request without a unit is a `Lead` like any other, with the wanted city, area and delivery level in the place of the unit.
  The database refuses half a unit. It is sent to the CRM, assigned and listed in the same way ([ADR 12](0012-viewing-requests-and-the-crm.md)).
- It has no unit and so no branch. It goes to the company in the setting `SpaceRequests:CompanyCode`, or else to the first active
  company. Without any company the visitor is asked to try again later.
- Another request of this kind by the same person joins their open deal for "any suitable space". A request for a unit does not.
- There is nothing to view until somebody finds a unit, so no viewing can be planned for it ([ADR 14](0014-viewings.md)).
- A unit keeps the list of delivery levels it offers: Core & Shell, fully finished, furnished, serviced. It can be saved without
  one, but not published, and a published unit cannot lose its last one.
- The levels are a list on the unit, so changing them counts as a change of the unit, and an older edit is refused. The price
  and the handover time of each level will get a table of their own, because Management approves prices and not the unit.
- A large space has 500 m² or more (W2). The limit is the setting `Website:LargeSpaceSqm`.

## Not there yet

- Prices and handover times for each level, which wait for questions Q21 and Q22 of the [stories](../user-stories/changes-and-questions.md).
- Finding a unit for such a request, and turning it into a request for that unit.
