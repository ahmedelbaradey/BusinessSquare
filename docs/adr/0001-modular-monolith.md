# 1. Modular monolith, following Learnexia

**Status:** accepted, December 2026

## Decision

One deployable API made of six modules: Identity, Organizations, Tenancy, Property, Inventory, Ownership. As in Learnexia:

- each module has Api, Application, Domain and Infrastructure projects, its own `DbContext`, database schema and migrations;
- requests go controller → MediatR → handler → service → repository → `DbContext`;
- the Application layer does not reference EF Core;
- a module never references another module. It uses interfaces in `BusinessSquare.Shared.Contracts`;
- no foreign keys cross schemas (see [ADR 5](0005-consistency-between-modules.md)).

## Where we differ from Learnexia

| Learnexia | Here | Reason |
|---|---|---|
| AutoMapper | explicit mapping and EF projections | AutoMapper needs a commercial licence from version 15 |
| NLog | `ILogger`, JSON to the console outside development | no extra dependency; hosts collect console output |
| Reads go through repositories | reads go through `Reader` classes that project straight to DTOs | lists load only what they show |
| Expected failures returned as results | thrown as typed exceptions, turned into responses in one place | the unit of work rolls back without extra code ([ADR 9](0009-errors-and-messages.md)) |
| Validation for commands | validation for commands and queries | bad paging and filters are refused the same way |

## Consequences

Modules can be extracted later, since they share only contracts. Until domain events exist, a module learns about changes in
another by asking, not by being told. Events and an outbox come with the Zoho integration work.
