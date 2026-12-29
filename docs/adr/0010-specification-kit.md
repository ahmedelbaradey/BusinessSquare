# 10. The specification and design kit

**Status:** accepted, December 2026

## Context

The [specification kit](../business-square-claude-code-kit/business-square-platform/CLAUDE.md) describes the whole platform: 85
screens, 78 rules and three phases. It was written for an empty project and differs from earlier decisions in places.

## Decision

The kit sets the scope, and its phases are built in small parts on the code that exists. The project owner decided on
29 December 2026:

| Question | Decision |
|---|---|
| Leads, offers and contracts | In scope, in the kit's order. They were excluded at first. |
| Occupancy rate | By area (rule R30), with the unit count beside it. Not built yet; [ADR 6](0006-unit-statuses.md) describes today's rate by count. |
| Other systems | HubSpot for leads and deals, Zoho Books for invoices and payments. |
| "Hybrid multi-tenancy" | One shared database with access checked on every request, as in [ADR 3](0003-tenancy-and-isolation.md). |
| Employee sign-in | Google. Passwords stay until it works. |
| Roles | Held in a company or a branch, one or more in each, as in [ADR 3](0003-tenancy-and-isolation.md). The kit scopes them by building; a branch can hold several. |

Values listed in the kit's `spec/open-values.csv` are asked for, never invented.

## The design in code

- `packages/ui/src/tokens.css` is a copy of the kit's tokens. Styles use the tokens, not their own colors.
- Fonts are served by the app itself, so no visitor's browser calls another company's server.
- `sections.ts` gives each part of the dashboard one name, address and icon, for the menu, headings and breadcrumbs.
- The browser tests check the main pages against WCAG 2.2 AA in both languages, on desktop and phone. A tool finds only part
  of the barriers, so this does not replace a review by people.

## Where the dashboard differs from the prototype

- The menu lists today's eight sections. The kit's groups come with their screens.
- The sign-in page has no Google button until Google sign-in works.
- The kit has no sign-out icon, so the one from the same Lucide set is used.
