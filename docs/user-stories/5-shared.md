# Shared stories

What all four platforms need: signing in, access, connections with other systems, and messages.
How to read a story, and what every story must also meet: [README](README.md). Questions (Q1, Q5 …): [changes-and-questions](changes-and-questions.md).

## Signing in

### SYS-01 Employees sign in with Google

As an employee, I want to sign in with my Business Square Google account, so that I need no extra password.

Phase 1 · Screen: signin · Rules: R28 · Status: Partly built · Missing: Google. Employees use a password until it works · Waits for: access to Google Workspace

- Only accounts of the company, and only people already added in Admin. Google handles the second step.
- After sign-in, the role decides which product opens. Once Google works, employees no longer use a password.

### SYS-02 Owners and tenants sign in

As an owner or tenant, I want to sign in safely, so that nobody else sees my figures.

Phase 2 · Screen: signin · Rules: R27 R28 · Status: Not built

- Password for both, and a second step for owners. After sign-in, the person's own product opens.
- An error never tells whether an account exists. Many wrong tries are slowed down.

### SYS-03 Accept an invitation

As an invited person, I want to open a link and set my password, so that I can start at once.

Phase 2 · Screen: acpt · Rules: R28 · Status: Not built

- Accounts exist by invitation only. A link works once and expires, and a new one can be asked for on the same page.

### SYS-04 Forgotten password and closed access

As a portal user, I want to reset my password myself, so that I do not have to call.

Phase 2 · Screen: signin · Rules: R28 · Status: Partly built · Missing: reset by email. Changing a password and ending other sessions work

- A reset ends all open sessions. Removing someone's access ends their sessions at once.
- Kit test: *Revoked person*.

### SYS-05 Only what I may see

As Business Square, I want the server to check role, place and agreement on every request, so that no address or tool can go around it.

Phase 1 · Screen: none · Rules: R17 R27 R65 · Client: O10 · Status: Partly built · Missing: portals, access for owners' people (ADM-74)

- One back end serves all four platforms, and all owners use one portal. Each person has their own user.
- A record that is not allowed answers "not found". A field that is not allowed is left out.
- Kit tests: *Role limits*, *Sales sees own records*, *Lease owner*.

### SYS-06 Private documents

As Business Square, I want contracts, statements and invoices opened by links that expire, so that a forwarded link is worthless.

Phase 1 · Screen: contract, stmt, inv · Rules: R29 · Client: A13 · Status: Not built

- All files are stored in the platform. Nothing is kept on Google Drive.
- Each download is recorded with person and time.

## Other systems

### SYS-07 Never lose a request

As Business Square, I want each request saved here before it goes to HubSpot, so that an outage loses no client.

Phase 1 · Screen: none · Rules: R06 R07 R25 · Status: Built

- The visitor gets an answer at once. The request is sent later and arrives once.
- One person is one contact. A repeated request joins the open deal for the same unit.
- Kit tests: *Request reaches Admin*, *Same phone twice*.

### SYS-08 HubSpot

As a Sales Employee, I want leads, deals and stages in HubSpot by themselves, so that I work in one place.

Phase 1 · Screen: leads, integ · Rules: R06 R07 R13 R26 R37 · Status: Partly built · Missing: the real connection. A labelled stand-in is used for development · Waits for: HubSpot access and field names

- A lead is in HubSpot within 1 minute, with unit, branch, source, language and campaign.
- Stages: New, Qualified, Visit, Proposal, Won, Lost. Viewings, offers and signed contracts move the deal.
- The same event arriving twice changes nothing.
- Kit test: *Tagged ad link*.

### SYS-09 Zoho Books

As a Finance employee, I want invoices, payments and balances from Zoho Books, so that there is one truth about money.

Phase 1 · Screen: integ, coll · Rules: R25 R26 · Status: Not built · Waits for: Zoho Books access, electronic invoicing duties

- We send billing requests, commissions and amounts due to owners. We read invoices, payments, balances and deposits.
- Reading invoices for the portals and collections comes in phase 2.

### SYS-10 WhatsApp assistant

As a visitor on WhatsApp, I want a quick first answer, so that I know my message arrived.

Phase 1 · Screen: chat · Rules: R34 R36 R37 · Status: Not built · Waits for: WhatsApp provider and numbers

- The assistant says that it is automatic and asks for a name, a need and a unit. It then makes a lead with branch, unit and source, and hands over.
- When it does not understand, it hands over at once.
- Kit test: *WhatsApp lead*.

### SYS-11 Units for our own assistant

As a developer of Business Square, I want to read published units with a key, so that an assistant gives correct answers.

Phase 1 · Screen: none · Rules: R50 · Status: Not built

- Unit, availability, and price or "on request". Never the range, a hidden unit or a hidden price.
- Kit tests: *Units API key*, *Unit leased in Admin*.

### SYS-12 Daily figures for the dashboard

As Management, I want units, availability and events in Looker Studio every morning, so that I can make my own charts.

Phase 1 · Screen: integ · Rules: R51 · Status: Not built · Waits for: Google Sheets, BigQuery or a direct connection

- The export runs every night, is documented and holds no personal data.

### SYS-13 Daily numbers of each unit

As Business Square, I want views, clicks, WhatsApp clicks, enquiries and viewings counted by unit and day, so that owners and reports use the same figures.

Phase 1 · Screen: none · Rules: R49 R62 · Status: Not built

- Counting starts in phase 1, so that owners find a history in phase 2. Only numbers are kept, without names.

## Messages

### SYS-14 Notifications

As a user, I want to be told when something needs me, so that I do not have to keep looking.

Phase 1 · Screen: none · Rules: R09 R20 R22 R63 R70 · Status: Not built · Waits for: an email service, WhatsApp provider

- In the app: new and assigned leads, approvals, reservations about to end, late work, visitors, requests.
- By email too: assignments, approvals, offers for owners, published statements, invitations, overdue invoices, contracts near their end.
- To visitors by WhatsApp or email: request received, viewing confirmed, moved, cancelled and a reminder.
- Each message opens the right record, in the reader's language. Phase 1 covers leasing. The rest comes with its screens.

## Quality

### SYS-15 For everyone, on every screen

As a person who uses a phone, a keyboard or a screen reader, I want every task to work for me, so that nobody is excluded.

Phase 1 · Screen: none · Rules: R04 · Status: Partly built · Missing: the screens that do not exist yet

- WCAG 2.2 AA in both languages, at 360, 800 and 1240 pixels, without sideways scrolling.
- Every status has a word and a shape. Every error says how to fix it.
- Admin and the portals can be added to the home screen of a phone.
- Kit tests: *Arabic parity*, *Keyboard and screen reader*.

### SYS-16 Accounts, backups and logs

As the owner of the company, I want code, hosting, domain and accounts in our name, so that we never depend on one supplier.

Phase 1 · Screen: none · Rules: R52 · Status: Not built

- The repository, hosting, domain, analytics and connected accounts belong to Business Square.
- Data is backed up every day, restoring is tried before launch, and access is logged.

### SYS-17 Data for all phases

As Business Square, I want the data structure of all three phases ready now, so that the portals and later tools need no rebuilding.

Phase 1 · Screen: none · Rules: R18 · Client: phases, section 5 of the document · Status: Partly built · Missing: the kit's structure with the additions below, agreed as one plan

- The plan holds the kit's data structure for all three phases, and the "Data to add" of the [added pages](6-added-pages.md).
- It adds what this document changes: several delivery levels for each unit, each with a price and a handover time, an Arabic and an English file for each contract, and users of an owner's leasing team.
- A later phase adds tables. It does not change the meaning of data that is already in use.
