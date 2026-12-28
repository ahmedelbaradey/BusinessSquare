# 8. Admin dashboard and API access

**Status:** accepted, December 2026

## Decision

- The dashboard is a Next.js app. The browser talks only to the app's own address, and the app passes requests on to the API.
- Tokens are kept in cookies that page scripts cannot read. The app renews them, once, even when many requests need it together.
- Requests that change data are refused if they come from another site.
- TypeScript types are generated from the API's OpenAPI description, so a changed endpoint shows up as a compile error.
- Lists are searched, filtered and paged by the API, and the page address records the choices.
- Layout uses logical CSS properties, so one stylesheet serves Arabic and English. Arabic is the default.
- The interface hides what a user may not do, but the API decides.

## Consequences

Renewing a session once is coordinated in the memory of one app instance. With several instances, the API's 30-second grace
period covers simultaneous renewals.
