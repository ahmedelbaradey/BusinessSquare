# Tenant Portal stories

A tenant is a company that rents space. Its administrator and employees sign in here. The portal keeps the look of the prototype.
How to read a story, and what every story must also meet: [README](README.md). Questions (Q1, Q5 …): [changes-and-questions](changes-and-questions.md).

Two rules hold for every story on this page:

- A company never sees anything of another company.
- A service appears only when it is switched on for the building. With a direct address, the page says it is off and the server refuses the request (R69).

Nothing of this portal is built yet, except the record of a company and its people in Admin.

## Every day

### TEN-01 Home

As a tenant employee, I want to see today's bookings and requests, so that I know what is planned.

Phase 2 · Screen: thome · Rules: R23 R27 R69 · Status: Not built

- Shortcuts to the services that are on: book a room, report a problem, order, register a visitor, ask the concierge.
- The next invoice appears only to people who may see invoices.
- A company with more than one office can switch between them.

### TEN-02 My office

As a company administrator, I want our contract terms and building details, so that I can look them up.

Phase 2 · Screen: office · Rules: R16 R29 · Status: Not built

- Start, end, rent and area, with the contract as a download. Other employees cannot open it.

### TEN-03 Book a meeting room

As a tenant employee, I want to find a free room for our group, so that I can book in under a minute.

Phase 2 · Screen: book · Rules: R23 R72 · Status: Not built · Waits for: hourly price of each room

- Only rooms that fit the group appear, with free times. The price and the cancellation rule show before I confirm.
- When two people confirm the same time, one succeeds. The other sees the nearest free times.
- A charged booking becomes a billing request.
- Kit test: *Same room, same time*.

### TEN-04 Cancel a booking

As a tenant employee, I want to cancel a room I do not need, so that others can use it.

Phase 2 · Screen: book, thome · Rules: R23 · Status: Not built

- Free until 24 hours before. Later the full price is charged, and I see that before I confirm.
- Kit test: *Late cancellation*.

### TEN-05 Report a problem

As a tenant employee, I want to report a fault with a photo, so that it is fixed quickly.

Phase 2 · Screen: mreq · Rules: R22 R72 · Status: Not built

- Type and description are required. "Is work stopped?" decides how fast we answer: 1 working hour or 1 working day.
- When a photo fails, the report is still sent and the photo can follow.

### TEN-06 Follow a repair and confirm it

As a tenant employee, I want to see progress and confirm the result, so that a repair is only closed when it works.

Phase 2 · Screen: track · Rules: R22 · Status: Not built

- Steps: received, assigned, in progress, my confirmation. Messages from the team show here.
- "Still a problem" opens it again. Without my answer it closes after 3 working days, after a reminder.
- Kit tests: *No answer after a repair*, *Repair is reopened*.

### TEN-07 Rate a repair

As a tenant employee, I want to rate the work from 1 to 5, so that Business Square knows how it went.

Phase 2 · Screen: track · Rules: R73 · Client: T7 · Status: Not built

- The rating can be given after closing and stays on the work order.

### TEN-08 Order from the buffet

As a tenant employee, I want to order drinks to our office or meeting room, so that guests are looked after.

Phase 2 · Screen: food · Rules: R24 R41 R72 · Status: Not built · Waits for: what each branch offers

- The menu shows what this branch offers, as included or with a price, and the total before I order.

## People and visitors

### TEN-09 Company users

As a company administrator, I want to invite and remove our people, so that only our team has access.

Phase 2 · Screen: users · Rules: R27 R28 R72 · Status: Not built

- An invitation goes by email. Removing someone signs them out at once, and their bookings stay with the company.
- The last administrator cannot be removed.
- Kit test: *Revoked person*.

### TEN-10 What each person may do

As a company administrator, I want to choose who can book, order, send requests or see invoices, so that costs stay under control.

Phase 2 · Screen: users · Rules: R72 · Client: T8 · Status: Not built

- A new person starts without invoices. A change works from the next request.

### TEN-11 Register a visitor

As a tenant employee, I want to register a visitor in advance, so that they enter without waiting.

Phase 2 · Screen: visit · Rules: R69 R70 R72 · Client: T1 · Status: Not built · Waits for: door system of each building

- Name, phone, day and time. The visitor gets a QR code or a message, and reception is told at once.
- The code works for one visit. Cancelling stops it. I am told when the visitor arrives.

### TEN-12 Access and parking

As a tenant employee, I want to ask for cards, parking and access after hours, so that our team can work.

Phase 2 · Screen: accs · Rules: R69 R72 · Client: T2 · Status: Not built · Waits for: door system of each building

- New, replaced or cancelled card, visitor parking, access after hours, air conditioning after hours. I see the status.

### TEN-13 Concierge

As a tenant employee, I want to ask the concierge for help, so that small tasks are done for us.

Phase 2 · Screen: conc · Rules: R69 R72 · Client: T3 · Status: Not built

- I write what I need and follow its status.

## Contract and money

### TEN-14 Ask to renew, resize or move

As a company administrator, I want to ask for a renewal, another size or another location, so that we can plan in time.

Phase 2 · Screen: creq · Rules: R16 R71 · Client: T4 · Status: Not built · Waits for: Q16

- We are reminded 90 days before the end. The request never changes the contract. The Leasing Manager answers it.

### TEN-15 Invoices

As a person who may see invoices, I want to view and download our invoices, so that we can pay on time.

Phase 2 · Screen: inv · Rules: R26 R29 R72 · Client: T5 · Status: Not built

- Outstanding, overdue and each invoice, from Zoho Books, with the time of the last update.
- There is no payment online. I can ask about an invoice.

### TEN-16 Statement, receipts and deposit

As a person who may see invoices, I want our statement of account, receipts, e-invoices and deposit, so that our accountant has everything.

Phase 2 · Screen: tacc · Rules: R26 R29 R68 R72 · Client: T5 · Status: Not built · Waits for: electronic invoicing duties

- Each can be downloaded. The deposit shows its amount and state.

## Building

### TEN-17 Building information

As a tenant employee, I want hours, emergency numbers, rules, Wi-Fi and announcements, so that I do not have to ask.

Phase 2 · Screen: binfo · Rules: R69 · Client: T6 · Status: Not built · Waits for: the details of each building

- The Wi-Fi password shows only when I ask for it.

### TEN-18 Mail, parcels and moving lists

As a tenant employee, I want to know when a parcel has arrived and what to do when we move, so that nothing is missed.

Phase 3 · Screen: extra · Rules: R69 · Client: T9 · Status: Not built

- A parcel shows until it is collected. The lists for moving in and out can be ticked off.

### TEN-19 Events, surveys and offers

As a tenant employee, I want to join events, answer short surveys and see offers, so that we benefit from the community.

Phase 3 · Screen: extra · Rules: R69 · Client: T9 · Status: Not built

- Saving a place stops when the event is full. Only approved offers appear.

### TEN-20 My account and help

As a tenant employee, I want to choose my language, change my password and ask for help, so that I can manage alone.

Phase 2 · Screen: tme · Rules: R28 · Status: Not built

- It looks like the owner's account page (OWN-28).
