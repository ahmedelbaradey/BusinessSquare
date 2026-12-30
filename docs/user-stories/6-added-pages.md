# Added pages

The kit draws 85 screens. Some stories need a page that nobody drew. These 14 pages fill the gap, so the platforms have 99 pages together. A drawing of each is in [index.html](index.html), under "Added pages".

- The pages follow the look, the components and the rules of the kit. The drawings are in English. In Arabic the page is mirrored, as everywhere else.
- **Who** is our proposal where the access table has no line for the page (Q20).
- **Data to add** lists what the kit's data structure does not have yet.
- What every page must also meet is in the [README](README.md).

## Phase 1

### nlead · Record a lead

Admin · Phase 1 · Story: ADM-20

- **Who:** Leasing Manager.
- **Shows:** Name, phone, email, company, what the client needs, unit or building, area, delivery level, move-in date, source, broker, campaign, and the employee who gets the lead.
- **Does:** Save the lead, or save it and plan a viewing. The page opens from the leads list.
- **Rules of the page:** Only name, phone and source are required. The source "Broker" also asks for a broker from the list. If the phone number is already known, the page shows the open deal before saving, and the new request joins it. The first source stays.
- **Test:** A lead with the source "Broker" and no broker is saved. The page refuses it and names the field.

### bill · Billing requests

Admin · Phase 1 · Story: ADM-41

- **Who:** Finance approves. Management looks.
- **Shows:** Number, tenant, what it is for, period, amount, tax rate, due date, status, and the invoice number from Zoho Books with its age.
- **Does:** Filter by status, open the contract, approve one or several, try a failed one again.
- **Rules of the page:** The amount and the tax rate come from the contract and cannot be typed. After approval the request is locked. When Zoho Books refuses it, the page shows the reason and the field to correct.
- **Data to add:** Tenant, period, source of the request and invoice number. A request for a room or a buffet order has no contract.
- **Test:** Zoho Books refuses a request. Finance sees the reason, corrects it, tries again, and one invoice exists.

### sets · Agreed values

Admin · Phase 1 · Story: ADM-80

- **Who:** Management changes. Super Admin looks.
- **Shows:** Each value with its meaning, the date it starts, and who changed it last. Groups: website, offers and approvals, contracts and deposits, owners, service times.
- **Does:** Change a value from a date, and open its history.
- **Rules of the page:** Every change asks first and says what it affects. It does not alter a signed contract, an approved offer or an agreement. Tax, hospitality and WhatsApp numbers keep their own pages.
- **Data to add:** A table for the values, with start date and employee.
- **Test:** The limit for large spaces changes from 500 to 400 m². The website shows a unit of 450 m² under large spaces, and the history names the employee.

### cms · Website content

Admin · Phase 1 · Story: ADM-75

- **Who:** Leasing Manager and Super Admin edit. Management approves.
- **Shows:** List of pages and services with their status, and an editor with English and Arabic side by side. A second tab holds the proof: number of locations, total area, client logos.
- **Does:** Save a draft, preview on desktop and phone, send for approval, approve or return with a comment, go back to an earlier version.
- **Rules of the page:** Both languages are required before sending. The website keeps the last approved text until the new one is approved. Proof stays hidden until it is approved.
- **Data to add:** Text of each page in both languages, with version, status and employee.
- **Test:** A changed text waits for approval. A visitor still reads the old text.

### hist · History of changes

Admin · Phase 1 · Story: ADM-76

- **Who:** Management and Super Admin look.
- **Shows:** Date and time, person, action, record, and the old and the new value. Downloads of private documents are listed too.
- **Does:** Filter by person, type of record, action and date, open the record, export the list.
- **Rules of the page:** Nobody can change or delete a line. A password or a key is never shown, only that it changed. The export is itself recorded.
- **Test:** An employee opens the address of this page without permission. The answer is "not found".

### priv · Privacy and terms

Website · Phase 1 · Story: WEB-24

- **Who:** Everyone.
- **Shows:** Two texts, privacy and terms, with a list of contents and the date of the last change. The page also has the choice for measuring cookies.
- **Does:** Change the choice for cookies, print, contact the company about own details.
- **Rules of the page:** The text is kept in "Website content" and Management approves it. Until the lawyer's text exists, the page is not published. The drawing shows headings only.
- **Test:** A visitor refuses measuring. No visit data goes to GA4 or Meta.

## Phase 2

### oask · Ask an owner for approval

Admin · Phase 2 · Story: ADM-51

- **Who:** Operations Manager asks. Management looks.
- **Shows:** List of requests with owner, unit, kind, cost, status and age. A form with kind, unit or building, text in both languages, cost and documents.
- **Does:** Send, withdraw before the answer, open the work order.
- **Rules of the page:** Kinds: repair above the limit, fit-out change, sign, early termination. The page shows the limit from the owner's agreement and says when approval is needed. Only owners with a management or sharing agreement are asked. An answer cannot be changed. The work order stays blocked until then.
- **Data to add:** Documents of a request, and its link to the work order.
- **Test:** A repair costs more than the limit in the agreement. The work order cannot start before the owner approves.

### hand · Handover report

Admin · Phase 2 · Story: ADM-59

- **Who:** Operations Manager, Branch Manager and Leasing Manager fill it in. Customer Service looks.
- **Shows:** Unit, contract, moving in or out, checklist by room, photos with a note, meter readings, keys and cards, and both confirmations.
- **Does:** Fill it in on a phone or tablet, also without a connection. Take photos, compare with the report for moving in, and let the tenant and the employee confirm.
- **Rules of the page:** Nothing can be confirmed while a point is open. After both confirmations the report is locked, and at moving in the unit becomes Occupied. The owner's copy leaves out the tenant's name.
- **Data to add:** Checklist with state and note for each point.
- **Test:** The connection drops during a report. After it returns, all points and photos are there once.

### rset · Meeting rooms and prices

Admin · Phase 2 · Story: ADM-63

- **Who:** Operations Manager changes. Branch Manager looks, for their own branch.
- **Shows:** Rooms by building with places, hours, price per hour, equipment, photos and status.
- **Does:** Add a room, change it, set a new price from a date, close it for a period.
- **Rules of the page:** A room without a price or a photo cannot be booked. A new price applies to new bookings only. Closing a room lists the bookings it affects before saving.
- **Data to add:** Opening hours, photos, equipment, status, and price with start date.
- **Test:** The price changes after a booking. The booking keeps its old price.

### buff · Buffet orders

Admin · Phase 2 · Story: ADM-65

- **Who:** Customer Service of the branch, and the Operations Manager. "Buffet employee" is not a role in the access table (Q20).
- **Shows:** Orders in three groups: new, delivered, cancelled. Each has company, person, place, wanted time, items and what is charged.
- **Does:** Mark as delivered, cancel with a reason, print.
- **Rules of the page:** New orders appear without loading the page again, with a sound that can be switched off. Only orders of the own branch appear. A delivered order with charged items becomes a billing request once.
- **Data to add:** Wanted time, note, reason for cancelling, and time of delivery.
- **Test:** Two employees tap "Delivered" on the same order. One billing request exists.

### bset · Building information and announcements

Admin · Phase 2 · Story: ADM-67

- **Who:** Branch Manager, for their own branch. Super Admin and Management, for all.
- **Shows:** Opening hours for each day, rules in both languages, emergency numbers, Wi-Fi, and announcements with start and end.
- **Does:** Change the information, write an announcement, see it as a tenant sees it, end it early.
- **Rules of the page:** Emergency numbers are required before the building appears in the portal. The Wi-Fi password is hidden until someone asks to see it. Tenants of other buildings never receive it.
- **Test:** An announcement ends at midnight. After that no tenant sees it.

### tme · My account and help

Tenant Portal · Phase 2 · Story: TEN-20

- **Who:** Every person of a tenant company.
- **Shows:** Name, email, phone, language, which messages arrive and how, devices that are signed in, and the contact of the building.
- **Does:** Change language, phone and password, sign out other devices, ask for help.
- **Rules of the page:** The email is changed only by the company administrator. A new password needs the old one and signs out the other devices. The bill of the company is on another page ("Account").
- **Data to add:** Choice of messages for each person.
- **Test:** A person changes the password on one device. The other device has to sign in again.

### acpt · Accept an invitation

All portals · Phase 2 · Story: SYS-03

- **Who:** An invited owner or tenant. Employees sign in with Google and do not need it.
- **Shows:** Who invites, for which company, the email, and the rules for the password. Owners also set up their second step.
- **Does:** Choose a language, set a password, accept the terms, ask for a new link.
- **Rules of the page:** A link works once and then expires. A used or expired link shows the same message, and does not say whether the account exists.
- **Data to add:** Invitation with expiry and time of use.
- **Test:** The same link is opened twice. The second time offers to ask for a new one.

## Phase 3

### news · Mail, events, surveys and offers

Admin · Phase 3 · Story: ADM-68

- **Who:** Customer Service adds. Management approves offers.
- **Shows:** Four tabs. Mail: company, arrival, collected. Events: time, places, who comes. Surveys: question, end, answers. Offers: text, end, status.
- **Does:** Add a parcel and mark it as collected, add an event or a survey, send an offer for approval.
- **Rules of the page:** A parcel tells its company at once. An event cannot take more people than it has places. Answers to a survey show totals, without names. An offer appears only after approval.
- **Data to add:** Description, end and place of an event. Text and buildings of an offer.
- **Test:** Two people take the last place of an event at the same time. One gets it, and the other sees that it is full.
