# 11. Owner agreements

**Status:** accepted, 29 December 2026

## Decision

On what terms a place is run belongs to a dated agreement, not to the property (R18). A property no longer has an operating model.

An agreement has a type and covers one place:

| Type | Meaning |
|---|---|
| Management | We run the place for the owner |
| Lease | We rent it from the owner and let it again |
| RevenueSharing | We divide what it earns |
| Fill | We only find customers for it |

- It covers the whole property, one building, one floor or one unit (`Coverage` and `PlaceId`). The place has to exist in the
  property. For the whole property `PlaceId` is the property itself, which the database checks.
- For the whole property, the owner who signs must hold a share on the first day. Shares are recorded per property only, so for a
  part any registered owner can sign: the landlord of one office has no share of the tower.
- When places inside one another both have a running agreement, the one for the smallest place decides. Occupancy uses this to
  leave out Fill units.
- What an agreement covers cannot be deleted until the agreement is terminated. Drafting and deleting take the same lock on the
  property ([ADR 5](0005-consistency-between-modules.md)).
- Finance drafts, Management activates and terminates. Finance may not open properties, so the Agreements section works from
  names: `GET properties/names` and `GET properties/{id}/agreements/places` ask for agreement permissions.

## Not there yet

Rent, fees, revenue shares and commission rules (R19, R59) are phase 2 of the kit. Nothing prevents two running agreements for the
same place; if one of them is Fill, the place counts as Fill.

## Existing data

The `AgreementCoverage` migration lets every existing agreement cover its whole property and renames the types. The
`OperatingModelLeavesProperty` migration drops the property's model, which for a property without an agreement was recorded
nowhere else.
