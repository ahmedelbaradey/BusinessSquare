# Business Square platform

Serviced and flexible offices in Egypt. Four products on one API: public website, Admin, Owner Portal, Tenant Portal. Arabic (right to left) and English are equal. Mobile first.

## Where to look, in this order
1. `docs/handoff.html`: what to build and why. When sources differ, this wins.
2. `spec/rules.csv`: business rules R01 to R78. Name the rule in the test that covers it.
3. `spec/screens.csv`: 85 screens with phase, role, actions and rules.
4. `spec/permissions.json` and `spec/owner-visibility.csv`: who sees what.
5. `spec/status-changes.csv`, `spec/acceptance-tests.csv`, `spec/agreed-values.csv`.
6. `spec/schema.sql`: starting data structure for all three phases, PostgreSQL 16.
7. `docs/prototype/index.html`: how each screen looks and behaves. It is a picture of the product, not code to reuse.
8. `design/`: tokens, component styles, logos, icons, Arabic and English texts.

Search the large HTML files. Do not read them whole.

## Technology
- Backend: .NET 10, ASP.NET Core, modular monolith, Clean Architecture. A module reads another only through its public interface.
- Frontend: React with one shared component library.
- Data: PostgreSQL.
- HubSpot is the master of leads and deals. Zoho Books is the master of invoices and payments.

## Never break these
- Permissions are checked on the server. Leave hidden fields out of the API response. Hiding them in React is a leak.
- Owners never receive price ranges, internal notes, or broker and employee commissions. Management and sharing owners never receive tenant names, unless the agreement allows it.
- Units run by Business Square are Premium. Fill units are Standard and never carry the managed badge or services.
- An offer outside the unit's price range is blocked.
- Tenants view and download invoices only. There is no online payment.
- Periods and limits are settings, not constants in code.
- Every screen works in both languages, at 360 px and up, and meets WCAG 2.2 AA.
- Never invent a business rule, price, testimonial or property. If `spec/open-values.csv` lists it as open, stop and ask.

## Working method
- Build in the order of the phases. Take one small slice at a time: database, API, screen, tests.
- Write the matching test from `spec/acceptance-tests.csv` with each slice, and run all tests before saying it is done.
- Keys and passwords stay out of the repository.
- When you add a build, run or test command, write it here.

## Commands
None yet.
