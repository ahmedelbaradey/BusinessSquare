# Owner Portal stories

Property owners sign in here. What they see depends on their agreement. The portal keeps the look of the prototype.
How to read a story, and what every story must also meet: [README](README.md). Questions (Q1, Q5 …): [changes-and-questions](changes-and-questions.md).

Two rules hold for every story on this page:

- What an owner may not see is left out of the answer of the server. It is never sent and then hidden.
- No owner ever receives the price range, internal notes, or the commissions of brokers and employees.

Nothing of this portal is built yet.

## Management and revenue sharing

### OWN-01 What I am owed

As an owner with a management agreement, I want to see the latest amount due and how it was calculated, so that I do not have to call.

Phase 2 · Screen: ownm · Rules: R17 R19 R20 · Status: Not built

- The page shows the last published amount, its calculation, occupancy, and the end of the agreement.
- A month that is being prepared is announced without a figure.

### OWN-02 My units

As an owner with a management or sharing agreement, I want to see each unit with area, status and rent, so that I know how my building is used.

Phase 2 · Screen: props · Rules: R17 R78 · Status: Not built

- Filters by floor and period. Tenant names are never shown.
- In a sharing agreement, rent for each unit appears only if the agreement says so. Otherwise totals appear.

### OWN-03 Performance over time

As an owner with a management or sharing agreement, I want occupancy by month with the reasons, so that I understand a change.

Phase 2 · Screen: perf · Rules: R17 · Status: Not built

- A reason appears in words when one was recorded.

### OWN-04 My agreement

As an owner with a management agreement, I want to read the terms and download the documents, so that I have them at hand.

Phase 2 · Screen: agr · Rules: R17 R29 · Status: Not built

- Only this owner's agreement appears. It cannot be changed here.

### OWN-05 Monthly statement

As an owner with a management agreement, I want each statement line by line and as a PDF, so that my accountant can use it.

Phase 2 · Screen: stmt · Rules: R19 R20 R21 R29 · Status: Not built

- Rent collected, less our fee, less approved maintenance. The PDF matches the page and exists in both languages.
- Earlier statements stay available. "Ask about this statement" sends a question to Finance.
- Kit tests: *Statement total*, *Owner before publishing*.

### OWN-06 Statement for revenue sharing

As an owner with a sharing agreement, I want the agreed rule in words above the figures, so that I can check my share.

Phase 2 · Screen: share · Rules: R18 R19 R21 R29 R76 · Status: Not built

- Collected revenue, repairs, other agreed deductions, revenue to share, and my share.
- Kit test: *Repairs in a sharing agreement*.

### OWN-07 Approve or reject a request

As an owner with a management or sharing agreement, I want to decide on large repairs and changes, so that nothing important happens without me.

Phase 2 · Screen: oappr · Rules: R17 R60 · Client: O4 · Status: Not built

- Requests: repairs above my agreement's limit, fit-out changes, signs and early termination.
- Rejecting needs a reason. I can ask a question first.
- An answer keeps its date and time and cannot be changed. A second, different answer is refused.
- Kit test: *Owner’s answer*.

### OWN-08 Maintenance on my units

As an owner with a management or sharing agreement, I want to see repairs, cost and who paid, so that I understand the deductions.

Phase 2 · Screen: omnt · Rules: R17 R61 R76 · Client: O5 · Status: Not built

- Number and type of repairs, cost of each, and who pays.
- The cost of a month equals the maintenance line in that statement. No tenant name appears.

### OWN-09 Contracts and deposits

As an owner with a management or sharing agreement, I want start, end and deposit of each unit, so that I can plan ahead.

Phase 2 · Screen: olease · Rules: R17 R61 · Client: O6 O7 · Status: Not built

- An alert appears 90 days before a contract ends. No tenant name appears.
- Kit test: *Names hidden from an owner*.

### OWN-10 Handover reports

As an owner with a management or sharing agreement, I want reports with photos for moving in and out, so that I know the state of my unit.

Phase 2 · Screen: ohand · Rules: R17 R29 R61 · Client: O8 · Status: Not built

- The report can be downloaded without the tenant's name.

### OWN-11 Listing results

As an owner with a management or sharing agreement, I want views, clicks, enquiries and viewings of each unit, so that I see that it is being marketed.

Phase 2 · Screen: mstat · Rules: R49 R62 R78 · Client: O9 · Status: Not built

- Figures by unit and by week, as numbers without names.

### OWN-12 Two agreements

As an owner with two buildings under different agreements, I want to switch between them, so that figures are never mixed.

Phase 2 · Screen: ownm, props, stmt, share, oappr, omnt, olease, ohand, mstat · Rules: R17 R18 R60 R61 R62 · Status: Not built

- Each page shows one building. Amounts of different agreements are never added together.
- An agreement that is not mine answers "not found".
- Kit tests: *Two agreements*, *Owner with two agreements*.

## Lease to Business Square

### OWN-13 My next payment

As an owner who leases to Business Square, I want to see the next payment and the end of the lease, so that I can plan.

Phase 2 · Screen: ownl · Rules: R17 · Status: Not built

- Nothing shows or hints at tenants, occupancy, their rent or collections, not even an empty field.
- Kit test: *Lease owner*.

### OWN-14 The place I leased

As an owner who leases to Business Square, I want to see what I leased, so that the record is clear.

Phase 2 · Screen: lprop · Rules: R17 · Status: Not built

- Only the leased place appears, with a link to the agreement and the payments.

### OWN-15 My lease

As an owner who leases to Business Square, I want my lease and its documents, so that I can look up the terms.

Phase 2 · Screen: lagr · Rules: R17 R29 · Status: Not built

- Rent, payment day, start, end and documents.

### OWN-16 Payments

As an owner who leases to Business Square, I want every payment with its status, so that I know what was paid.

Phase 2 · Screen: lpay · Rules: R17 R26 · Status: Not built

- Scheduled and paid amounts come from Zoho Books. I can ask about a payment.

## Fill: Business Square finds the tenant

### OWN-17 Overview for a Fill owner

As a Fill owner, I want to see free units, interest and offers, so that I know what needs my answer.

Phase 2 · Screen: fown · Rules: R42 R78 · Client: O10 · Status: Not built

- Available units, enquiries, viewings, offers waiting and commission due.
- All owners use the same portal. It is separate from Admin, because Admin holds price ranges and names that an owner must never receive.
- Collections and settlements do not appear, because I collect the rent.

### OWN-18 Mark a unit as leased or paused

As a Fill owner, I want to close a unit that I let myself, so that nobody visits it in vain.

Phase 2 · Screen: fprop · Rules: R42 R45 R78 · Client: O10 · Status: Not built

- The unit leaves the website at once, and Sales is told. A booked viewing is named in that message.
- After I open it again, it stays hidden until an employee publishes it.
- Kit test: *Fill owner closes a unit*.

### OWN-19 Ask for another price

As a Fill owner, I want to ask for a new price, so that my unit matches the market.

Phase 2 · Screen: fprop · Rules: R33 R45 · Client: O10 · Status: Not built

- The old price stays until Management approves. I am told the decision. I am never told the price range.

### OWN-20 List a new unit

As a landlord, I want to send a unit with photos and price, so that Business Square can let it.

Phase 2 · Screen: fnew · Rules: R40 R47 · Client: W11 W15, remove Premium and Standard · Status: Not built · Waits for: text and signing of the listing terms, and whether every landlord needs a Fill agreement

- Name, area, at least one delivery level (of four, with Core & Shell) and a price for each are required. Floor and photos can follow.
- Without signed terms the unit cannot be sent.
- I see whether it waits, was published, or came back with a comment. No class is shown.
- Kit test: *Unsigned terms*.

### OWN-21 Interest in my units

As a Fill owner, I want to follow enquiries and viewings, so that I see progress.

Phase 2 · Screen: fact · Rules: R42 R43 · Status: Not built

- Before registration I see only "Interested company" and the area. After it I see the company name, never its phone or email.
- Kit test: *Hidden client name*.

### OWN-22 Accept or refuse an offer

As a Fill owner, I want to accept or refuse an offer myself, so that nobody commits my unit without me.

Phase 2 · Screen: fact · Rules: R44 R78 · Client: O10 · Status: Not built · Waits for: how long an owner may take

- **Only the owner answers, unless Management gave this permission to someone else** (OWN-23).
- I see client, unit, rent, term and the commission I will owe. Refusing needs a reason.
- Tapping twice saves one answer, with the first date and time.
- Kit test: *Fill owner answers*.

### OWN-23 Answer for an owner

As the person an owner relies on, I want to answer offers when Management has allowed it, so that a deal does not wait while the owner is away.

Phase 2 · Screen: fact · Rules: R27 R44 · Client: O10 · Status: Not built · Waits for: Q8

- The permission is for one owner or agreement. Management can take it back at any time.
- The answer shows the name of the person who gave it and that it was for the owner. The owner is told.
- Without the permission, the same person can look but cannot answer. The server refuses it.

### OWN-24 Upload the signed contract

As a Fill owner, I want to upload the contract I signed, so that my unit is closed.

Phase 2 · Screen: fact · Rules: R58 · Client: O1 O2 · Status: Not built · Waits for: who prepares this contract

- Length and file are required. The unit becomes Leased and my commission appears at once.

### OWN-25 My Fill agreement

As a Fill owner, I want to see commission rules, client protection and dates, so that I know what I agreed to.

Phase 2 · Screen: fagr · Rules: R29 R42 R46 R59 · Client: O3 · Status: Not built

- Both commission rules, the protection period and the documents.

### OWN-26 Commissions I owe

As a Fill owner, I want to see each commission with its due date, so that I pay on time.

Phase 2 · Screen: fcom · Rules: R26 R42 R46 R58 R59 · Client: O2 · Status: Not built

- Unit, client, amount, due date and status. I can ask about a commission.
- Kit test: *Fill contract of 12 months*.

### OWN-27 Results of my listings

As a landlord, I want views, clicks, WhatsApp clicks, enquiries and viewings by week and by day, so that I can judge the price.

Phase 2 · Screen: fstat · Rules: R42 R49 R62 R78 · Client: O9 · Status: Not built

- Only my own units. Another landlord's unit answers "not found". The figures can be downloaded.
- Kit test: *Own statistics*.

### OWN-29 The owner's leasing team

As a member of a Fill owner's leasing team, I want my own sign-in, so that I can follow offers and keep units up to date without the owner's password.

Phase 2 · Screen: fown, fprop, fnew, fact · Rules: R27 R42 R45 · Client: O10 · Status: Not built

- I see the units, enquiries, viewings and offers of the buildings I have access to.
- I update units: mark as leased or paused, ask for a new price, and send a new unit.
- I cannot accept or refuse an offer unless Management gave me that permission (OWN-23). The server refuses it.
- The agreement and the commissions do not reach me. They are not on the client's list for this role.
- Management gives and removes my access (ADM-74).

## Every owner

### OWN-28 My account and help

As an owner, I want to see my details, choose my language and ask for help, so that I can manage alone.

Phase 2 · Screen: acct · Rules: R31 · Status: Not built

- Bank details cannot be changed here. The page explains that an employee confirms them by phone.
