# 5. Consistency between modules

**Status:** accepted, December 2026

## Context

Units belong to floors, and ownership belongs to properties, but those tables are in different modules, so the database cannot
enforce the links with foreign keys.

## Decision

- The module being changed asks the other through a contract, for example "does this floor exist?" or "is this property in use?".
- Operations that could conflict, such as adding a unit or drafting an agreement while its floor is being deleted, take the same PostgreSQL advisory lock
  on the property for the length of the transaction.
- A unit keeps a copy of its property, building and operating organization. A unit cannot move to another property.
- Records people edit carry a version. Saving over someone else's change is refused with 409.
- Deleting marks a record as deleted. Every change is written to the module's audit log in the same transaction.

## Consequences

This works because all modules share one database. A module that is extracted will need events instead.
