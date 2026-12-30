# Admin stories

Employees of Business Square work here. Admin keeps the look it has now.
How to read a story, and what every story must also meet: [README](README.md). Questions (Q1, Q5 …): [changes-and-questions](changes-and-questions.md).

## Dashboard

### ADM-01 Start page for each role

As an employee, I want a start page with my own work and figures, so that I know what to do first.

Phase 1 · Screen: dash · Rules: R30 R64 R65 · Client: A1 A4 · Status: Partly built · Missing: figures by role, viewings of today, leads by source

- Sales, Leasing Manager, Branch Manager, Finance and Management each get their own view. Each role sees only what it can open. Sales sees own leads, viewings, offers and commissions. Finance sees invoiced, collected, outstanding and deposits.
- Occupancy is occupied area divided by lettable area, with the number of units beside it.
- Management and the Leasing Manager see leads by source (website, WhatsApp, campaign, broker, referral, walk-in), with a link to the cost of each (ADM-27).
- Every total opens the records behind it.

### ADM-02 Alerts

As a manager, I want to see what is late or at risk, so that nothing is forgotten.

Phase 1 · Screen: dash · Rules: R63 R77 · Client: A3 · Status: Not built

- Alerts: leads not contacted within 2 hours, overdue rent, late maintenance, contracts ending in 90 days, waiting approvals, a missing campaign month, and leads not sent to HubSpot.
- Each opens its list. Each role sees only the alerts it can act on.
- Rent and maintenance alerts start in phase 2, with their screens.

### ADM-03 Approvals waiting for me

As a manager, I want one list of what waits for my decision, so that I do not hold others up.

Phase 1 · Screen: dash · Rules: R11 R12 R20 · Status: Not built

- The list holds offers, contracts, commissions, settlements, price requests, discounts and new units, for the roles that decide them.
- A decided item leaves the list on every screen.

## Portfolio

### ADM-04 Properties, buildings and floors

As a Branch Manager, I want to record our buildings and floors, so that units have a place.

Phase 1 · Screen: none · Rules: R08 R65 · Status: Built

- A property has buildings, and buildings have floors, with names in both languages.
- A place with units or a running agreement cannot be deleted.
- A Branch Manager changes only their own branch.

### ADM-05 Units list

As a Leasing Manager, I want to find units by property and status, so that I know what I can let.

Phase 1 · Screen: units · Rules: R01 R08 R78 · Status: Partly built · Missing: price, export, publishing several units at once

- Physical, commercial and website status stay in separate columns.
- Publishing several units skips those that fail a rule and says why for each.
- The list can be exported with the filters in use.

### ADM-06 Unit details

As an employee, I want one page with everything about a unit, so that I can answer questions and act.

Phase 1 · Screen: aunit · Rules: R08 R33 R40 R78 · Client: W11 W15 · Status: Partly built · Missing: Core & Shell, several delivery levels, price and range, history, linked offer and contract

- The page shows area, floor, the delivery levels offered, four statuses, agreement, photos, history and linked records.
- At least one delivery level is required, of four: Core & Shell, fully finished, furnished and serviced. Each level offered has its own handover time.
- The price range appears only to roles that may see it.
- When two people edit at once, the older version is refused and the newer data is shown.

### ADM-07 Publish or hide a unit

As a Leasing Manager, I want to publish a unit when it is ready, so that visitors can find it.

Phase 1 · Screen: aunit, units · Rules: R01 · Status: Partly built · Missing: price choice, units with a known free date

- A unit can be published when it is physically ready, open, vacant or with a known free date, and has a photo, an area and a price choice.
- When something is missing, the page lists it.
- A published unit that stops meeting the rule is hidden at once. Only a person publishes it again.

### ADM-08 Block a unit

As a Branch Manager, I want to block a unit for a time, so that nobody offers it.

Phase 1 · Screen: aunit · Rules: R10 · Status: Built

- A reason and an end date are required. The block leaves the website at once.

### ADM-09 Photos

As a Leasing Manager, I want to add real photos and choose the cover, so that visitors see the actual space.

Phase 1 · Screen: aunit · Rules: R32 · Client: W10 · Status: Partly built · Missing: description of each photo in Arabic and English · Waits for: photographs, file types and sizes

- The first photo is the cover. Each photo has a description in both languages for people who cannot see it.
- No photo from the prototype goes live.

### ADM-10 Reservation

As a Sales Employee, I want the unit held while my offer is decided, so that nobody else takes it.

Phase 1 · Screen: aunit, offer · Rules: R09 · Status: Not built

- Submitting an offer reserves the unit for 7 days, which is a setting, and hides it from the website.
- Sales is warned the day before the end. The unit is then released by itself.
- A longer reservation needs a reason and a manager's approval.

### ADM-11 Price range

As Management, I want a lowest and a highest price for each unit, so that nobody offers below what we accept.

Phase 1 · Screen: prices · Rules: R33 R78 · Client: W15 · Status: Not built · Waits for: the prices, Q11 Q21

- Only Management changes a range. The highest price is above the lowest, and the listed price stays inside.
- The old range stays in the history.
- The range is never sent to the website, a portal or a broker.

### ADM-12 Listed price

As a Leasing Manager, I want to set the price that visitors see, so that the website is right.

Phase 1 · Screen: aunit, prices · Rules: R02 R33 · Client: W15 · Status: Not built

- For each delivery level offered, I set the price per m², or "Price on request". The page shows the monthly total at once.
- A price outside the range is refused. Management approves a change before visitors see it.

### ADM-13 Occupancy map

As a Branch Manager, I want to see each floor with its units, so that I see at once what is free.

Phase 1 · Screen: occ · Rules: R08 · Status: Not built

- Each unit shows its number and its status in words and an icon, not by color alone.
- A unit opens its details.

### ADM-14 Building services and badge

As Management, I want to switch the badge and each service on or off for a building, so that we only promise what exists.

Phase 1 · Screen: svcs · Rules: R24 R56 R69 · Client: A5 W4 W5 · Status: Not built

- Only Management and Super Admin change it. Operations and Customer Service can look.
- Switching the badge off removes the service icons too. A service that is off disappears from the website and the Tenant Portal.
- For a Fill building there is nothing to switch, and the server refuses it.
- Kit tests: *Badge on Fill*, *Service switched off*.

### ADM-15 Approve a landlord's unit

As a Leasing Manager, I want to check a unit that a landlord sent, so that only correct units go live.

Phase 2 · Screen: appr · Rules: R33 R47 R78 · Status: Not built · Waits for: Q18

- The unit shows its data, photos and whether the listing terms are signed.
- It is published only after Management sets the price range and an employee approves it.
- Returning needs a comment, which the landlord sees.

## Leads

### ADM-16 Leads list

As a Leasing Manager, I want every request in one list, so that no client is lost.

Phase 1 · Screen: leads · Rules: R06 R25 R26 R34 R55 R63 · Status: Partly built · Missing: broker, referral and WhatsApp sources, requests without a unit (started)

- Each lead shows interest, source, status in HubSpot, employee and whether it was sent.
- Values owned by HubSpot are read only and show their age.
- A lead that could not be sent shows a readable reason and "try again".
- A lead not contacted within 2 hours is marked.

### ADM-17 Assign a lead

As a Leasing Manager, I want to give each lead to an employee, so that one person is responsible.

Phase 1 · Screen: leads, chat · Rules: R37 · Status: Built · Note: works with the HubSpot stand-in until SYS-08

- The assignment counts after HubSpot confirms it. The employee then sees the lead and is told.

### ADM-18 Choose between two contacts

As a Leasing Manager, I want to decide when phone and email belong to two people, so that clients are not mixed up.

Phase 1 · Screen: leads · Rules: R07 · Status: Built

- The question appears only when phone and email point to different contacts. Otherwise the request joins the contact by itself.
- Kit test: *Same phone twice*.

### ADM-19 My leads

As a Sales Employee, I want to see only my own leads, so that I can focus and clients stay private.

Phase 1 · Screen: leads · Rules: R65 · Client: A4 · Status: Built

- A colleague's lead answers "not found", also with its direct address. The unit list is refused.
- Kit test: *Sales sees own records*.

### ADM-20 Record a lead by hand

As a Leasing Manager, I want to add a walk-in, a referral or a broker's client, so that every lead has a source.

Phase 1 · Screen: nlead · Rules: R34 · Status: Not built

- A source is required. The source "broker" also names a broker.
- The first source stays when duplicates are joined.

### ADM-21 Read WhatsApp conversations

As an employee, I want to read the conversation behind a lead, so that I do not ask the client twice.

Phase 1 · Screen: chat · Rules: R36 R37 R65 R78 · Client: A4 · Status: Not built · Waits for: WhatsApp provider

- **A Sales Employee sees only the conversations of their own clients.** Any other conversation answers "not found", also with its direct address.
- A conversation that is not assigned is visible to the Leasing Manager, Management, Customer Service and Super Admin, not to Sales.
- When a lead moves to another employee, the conversation moves with it.
- The conversation shows its source, branch, unit and availability.

### ADM-22 Take over a WhatsApp conversation

As a Sales Employee, I want to answer my client myself, so that the client talks to a person.

Phase 1 · Screen: chat · Rules: R36 · Client: A4 · Status: Not built · Waits for: WhatsApp provider

- After I take over, the assistant stops. A closed conversation stays on the lead.
- Kit test: *Assistant stops*.

### ADM-23 Viewings calendar

As a Branch Manager, I want to see the viewings of each day, so that I can receive every client.

Phase 1 · Screen: view · Rules: R13 R37 R65 · Client: A4 · Status: Built · Note: a message to the visitor (SYS-14)

- A viewing has a unit, a time and an employee, and can be planned, moved and cancelled.
- A Sales Employee sees their own viewings. A Branch Manager sees their own branch.

### ADM-24 Outcome of a viewing

As a Sales Employee, I want to record how the visit went, so that the next step is clear.

Phase 1 · Screen: view · Rules: R13 · Status: Built · Note: works with the HubSpot stand-in until SYS-08

- One outcome is required: interested, not suitable or did not attend. HubSpot is told.

### ADM-25 Brokers

As a Leasing Manager, I want a record for each broker, so that their clients and commissions are clear.

Phase 1 · Screen: brok · Rules: R34 · Status: Not built

- A broker has name, phone, leads, signed contracts and commissions. A broker has no sign-in.

### ADM-26 Type in campaign costs

As a Finance employee, I want to type the cost of each campaign once a month, so that cost per client is right.

Phase 1 · Screen: cost · Rules: R77 · Client: A2 · Status: Not built

- A month counts only when every campaign has an amount. 0 is a valid amount.
- The page names the missing month. A correction keeps the old amount in the history.
- Kit test: *Missing month*.

### ADM-27 Cost of a lead and a deal

As Management, I want the cost per lead and per signed deal, so that I know which campaign pays off.

Phase 1 · Screen: cost · Rules: R34 R64 · Client: A2 · Status: Not built

- Cost per lead is cost divided by leads. Cost per deal is cost divided by signed deals.
- Without a signed deal the page says so and shows no number.
- Management and Finance type costs. The Leasing Manager looks.
- Kit test: *No signed deal*.

## Offers and contracts

### ADM-28 Prepare an offer

As a Sales Employee, I want to prepare an offer for my client, so that it can be approved quickly.

Phase 1 · Screen: offer · Rules: R09 R11 R33 R65 R66 R78 · Client: W15 · Status: Not built · Waits for: how Sales chooses a unit, Q11 Q21

- The offer names one delivery level, with its price, handover time, term, deposit and end date. The unit must still be free.
- A price outside the range is refused, with the allowed range. After Management changes the range, the same offer can be sent.
- A discount inside the range goes to the role that decides discounts (ADM-31).
- When someone else reserved the unit, the page says so.
- Kit test: *Price outside the range*.

### ADM-29 Approve or return an offer

As a Leasing Manager, I want to approve offers inside the range, so that clients get a quick answer.

Phase 1 · Screen: offer · Rules: R11 R12 · Status: Not built

- Returning needs a comment. An approved offer is locked, and a change makes a new version.
- Nobody approves their own offer: when a Leasing Manager prepares it, Management approves.
- Kit test: *Own approval*.

### ADM-30 The client's answer

As a Sales Employee, I want to record the client's answer, so that a contract can follow or the unit is free again.

Phase 1 · Screen: offer · Rules: R09 · Status: Not built

- Accepted: a contract can be made. Refused or past its end date: the unit is released.
- A deal closed as lost in HubSpot cancels an open offer.

### ADM-31 Discounts, waivers and exceptions

As a manager, I want each kind of exception to reach the right person, so that decisions are clear.

Phase 1 · Screen: inap · Rules: R12 R33 R60 R66 · Client: A8 · Status: Not built

- Discounts go to the Leasing Manager. Fee waivers and contract exceptions go to Management. This is a setting.
- A discount never passes the price range. Returning needs a comment.
- From phase 2 the page also shows requests that wait for a property owner.

### ADM-32 Make a contract from an offer

As a Leasing Manager, I want the contract to copy the accepted offer, so that nothing is typed twice or changed by mistake.

Phase 1 · Screen: contract · Rules: R14 R16 R78 · Status: Not built · Waits for: Q19

- Tenant, unit, rent, deposit and term come from the offer. A difference restarts the approval and is shown.
- Two contracts cannot cover one unit on the same day. The other contract is named.
- The contract shows its payment schedule and which documents are missing.

### ADM-33 Type of use and tax

As a Leasing Manager, I want to state how the unit is used, so that the right tax is applied.

Phase 1 · Screen: contract, tax · Rules: R38 · Status: Not built · Waits for: tax rates

- A contract without a type of use cannot be approved.
- The rate comes from Settings. An approved contract keeps its rate when the rate changes later.
- Kit tests: *Contract without type of use*, *Rate changes later*.

### ADM-34 Approve a contract

As a Leasing Manager, I want to approve or return a contract, so that only correct contracts are signed.

Phase 1 · Screen: contract · Rules: R11 R12 R14 · Status: Not built

- A contract cannot be approved before its offer. The page links to the offer.
- Nobody approves their own contract. Approval sends the first billing request to Finance.
- Kit test: *Contract before offer*.

### ADM-35 Contracts in Arabic and English

As a Leasing Manager, I want each contract in Arabic and English, kept in the platform and linked to its unit, so that I find it in seconds.

Phase 1 · Screen: contract, aunit · Rules: R29 · Client: A13 · Status: Not built

- A contract holds an Arabic and an English file. The page shows which one is missing.
- The files are stored in the platform and open from the contract and from the unit. Google Drive is not used.
- Only people who may see the contract can open the files. Each download is recorded.
- A new file does not replace the old one. Earlier versions stay, with person and time.
- An upload that fails can be tried again without typing anything twice.

### ADM-36 Signed copy

As a Leasing Manager, I want to upload the signed contract, so that the deal is final.

Phase 1 · Screen: contract · Rules: R15 R35 · Status: Not built

- The unit becomes "Signed, before handover". It is not occupied yet.
- The commissions are recorded, and HubSpot is told that the deal is won.
- Kit test: *Commission on signature*.

### ADM-37 Hand over the unit

As an Operations Manager, I want both sides to confirm the handover, so that the unit counts as occupied from the right day.

Phase 1 · Screen: contract, occ · Rules: R15 · Status: Not built · Waits for: Q14

- The unit becomes Occupied only after both sides confirm, not on the start date.
- When the start date passes without a handover, the manager is told.
- Kit test: *Occupied after handover*.

### ADM-38 End of a contract

As a Branch Manager, I want a vacated unit to wait for an inspection, so that we never offer a damaged office.

Phase 1 · Screen: aunit, contract · Rules: R01 R08 · Status: Partly built · Missing: the link to contracts

- At the end date, or an agreed early end, the unit becomes vacant and waits for inspection. After "Ready" it can be published.

### ADM-39 Tax rates

As a Finance employee, I want to change the tax rate for a type of use, so that we follow the law without a new release.

Phase 1 · Screen: tax · Rules: R38 · Status: Not built · Waits for: the accountant and the lawyer

- Finance edits and Management approves. A new rate applies to new contracts only.

### ADM-40 Commissions

As Management, I want to approve each commission before it is paid, so that every payment is justified.

Phase 1 · Screen: comm · Rules: R35 R46 R59 R65 · Client: A4 · Status: Not built · Waits for: commission rates

- Each signed contract records the broker's and the employee's commission: amount, approval and payment. The system never assumes a rate.
- Finance checks, Management approves, and the amount is locked and sent to Zoho Books.
- Sales sees only their own. Commissions that Fill owners owe have their own list, from phase 2.

### ADM-41 Billing requests

As a Finance employee, I want to approve each billing request, so that Zoho Books gets correct invoices only.

Phase 1 · Screen: bill · Rules: R25 R26 R38 · Status: Not built

- A request shows contract, tenant, period, amount, due date and tax rate.
- After approval Zoho Books makes the invoice. If it refuses, Finance sees why and tries again.

## Fill agreements

### ADM-42 Register a client

As a Leasing Manager, I want to register a client before the owner sees the name, so that our commission is protected.

Phase 2 · Screen: regs · Rules: R42 R43 · Status: Not built · Waits for: Q12

- The registration keeps client, unit, employee, date and time. Nobody can edit or delete it, not even a Super Admin. A correction is a new entry.
- Before that, the owner sees only "Interested company" and the area.
- Kit tests: *Registration is permanent*, *Hidden client name*.

### ADM-43 Send an offer to a Fill owner

As a Leasing Manager, I want to send an approved offer to the owner and see the answer, so that we can go on to the contract.

Phase 2 · Screen: regs · Rules: R42 R44 R78 · Client: O10 · Status: Not built · Waits for: how long an owner may take

- Only a registered client and an approved offer can be sent.
- The answer shows who gave it, for which owner, and the date and time. Sales is told.
- If the owner closes the unit meanwhile, the offer stops and Sales is told.

### ADM-44 Fill before the portal exists

As a Leasing Manager, I want to work with Fill owners before their portal is ready, so that we do not wait for phase 2.

Phase 1 · Screen: none · Rules: R42 R43 R44 · Client: O10 · Status: Not built · Waits for: Q12

- Each Fill owner gets a monthly report with what the portal will show later.
- An employee who holds the owner's permission to answer records the answer, with the owner's proof attached.

### ADM-45 Signed Fill contract

As a Leasing Manager, I want to upload the contract that the owner signed, so that the unit closes and our commission is recorded.

Phase 2 · Screen: regs · Rules: R58 R59 · Client: O1 O2 · Status: Not built · Waits for: who prepares this contract

- Length and file are required. The unit becomes Leased.
- The commission follows the owner's rule and appears for us and for the owner in the same step. It stays the same if the rule changes later.
- Kit test: *Fill contract of 12 months*.

### ADM-46 Requests from Fill owners

As Management, I want to decide on price changes that owners ask for, so that prices stay inside our range.

Phase 2 · Screen: fillq · Rules: R33 R45 · Status: Not built

- The Leasing Manager checks and Management decides. The old price stays until then.
- A price outside the range cannot be approved. The page leads to the range.
- Units that an owner marked as leased, paused or open again are listed too.

## Owners

### ADM-47 Owners and agreements

As a Finance employee, I want all agreements with owners in one list, so that I know the terms of each building.

Phase 2 · Screen: owns · Rules: R17 R18 · Status: Partly built · Missing: fees, shares, rent, commission rules, documents, last settlement

- An agreement has a type, dates and a place: property, building, floor or unit.
- Finance prepares it and Management approves it.
- A building can move to another type of agreement without losing its history.

### ADM-48 Commission rules of a Fill agreement

As a Finance employee, I want two commission rules in each Fill agreement, so that the system calculates the right amount.

Phase 2 · Screen: owns · Rules: R46 R59 · Client: O3 · Status: Not built

- One rule is for contracts longer than a year, one for a year or less. Twelve months counts as a year or less.
- They start at one month's rent and half a month's rent, due 30 days after signing.
- A signed contract keeps its amount.

### ADM-49 Prepare a settlement

As a Finance employee, I want the month calculated from its sources, so that the owner gets a correct statement.

Phase 2 · Screen: settle · Rules: R19 R20 R76 · Status: Not built

- Management agreement: rent collected, less our fee, less approved maintenance.
- Revenue sharing: repairs and agreed deductions come off before the owner's share. Repairs have their own line.
- Every line shows its source. Late figures from Zoho Books block publishing.
- Kit tests: *Statement total*, *Repairs in a sharing agreement*.

### ADM-50 Publish a settlement

As Management, I want to publish or return a settlement, so that owners see only what I checked.

Phase 2 · Screen: settle · Rules: R20 R21 · Status: Not built

- The owner sees nothing before publishing, also with a direct address.
- A published statement never changes. A mistake is corrected in the next period or with a corrected statement, and the old one stays.
- Kit test: *Owner before publishing*.

### ADM-51 Ask an owner for approval

As an Operations Manager, I want to ask the owner before a large repair, so that the work is agreed.

Phase 2 · Screen: oask · Rules: R60 · Client: O4 · Status: Not built

- Needed for repairs above the agreement's limit, which starts at EGP 10,000, and for fit-out changes, signs and early termination.
- The request has a text in both languages, a cost and documents. Work above the limit cannot start before the answer.

### ADM-52 Our lease beside the tenants' contracts

As Management, I want to compare our lease with each tenant's contract, so that we never promise more than we have.

Phase 2 · Screen: b2b · Rules: R67 · Client: A6 · Status: Not built

- End date, yearly increase and termination notice stand side by side, and every difference is marked in words.
- Only Management, the Leasing Manager and Finance see the page.
- Kit test: *Contracts back to back*.

## Tenants and money

### ADM-53 Tenants

As a Leasing Manager, I want to see each tenant company with its contract, so that I can plan renewals.

Phase 2 · Screen: tens · Rules: R16 · Status: Partly built · Missing: contract end, renewal state, links to HubSpot and Zoho Books

- Companies whose contract ends soon come first.
- The first portal user can be invited after the handover.

### ADM-54 Renew a contract

As a Leasing Manager, I want to start a renewal from the current terms, so that it takes little time.

Phase 2 · Screen: tens, contract · Rules: R12 R16 · Status: Not built

- The renewal is a new contract with the usual approval. The dates cannot overlap.

### ADM-55 Security deposits

As a Finance employee, I want to see every deposit and when it is due back, so that we return it on time.

Phase 2 · Screen: deps · Rules: R26 R68 · Client: A7 · Status: Not built

- Each deposit has tenant, unit, amount and due date: 30 days after the end unless the contract says otherwise.
- The money itself is recorded in Zoho Books.

### ADM-56 Rent and collections

As a Finance employee, I want invoices and payments from Zoho Books beside our contracts, so that I can follow late rent.

Phase 2 · Screen: coll · Rules: R26 · Status: Not built

- Invoiced, collected, outstanding and collection rate, with filters and export.
- Nothing can be edited here. Figures show their source and age.

## Operations

### ADM-57 Work orders

As an Operations Manager, I want all repairs in one list, so that urgent work comes first.

Phase 2 · Screen: work · Rules: R22 R73 · Status: Not built

- "Work is stopped" goes to the top, with an answer within 1 working hour. Other problems are answered within 1 working day.
- I set priority, person or supplier, date and who pays. Late work is marked.
- The tenant's rating stays on the work order.

### ADM-58 Complete a repair

As a technician or Operations Manager, I want to close a repair with a note and a photo, so that the tenant can check it.

Phase 2 · Screen: work · Rules: R22 · Status: Not built

- The tenant is asked to confirm. "Still a problem" opens it again with its history.
- Without an answer it closes after 3 working days, after a reminder. Friday and Saturday do not count.
- Kit tests: *No answer after a repair*, *Repair is reopened*.

### ADM-59 Handover report

As an Operations Manager, I want a checklist with photos, meter readings and keys, so that nobody argues at the end.

Phase 2 · Screen: hand · Rules: R15 R61 · Client: O8 · Status: Not built

- It works on a phone or tablet for moving in and moving out, and keeps entries without a connection.
- Tenant and Business Square both confirm. The owner's copy leaves out the tenant's name.

### ADM-60 Requests from tenants

As a Customer Service employee, I want visitors, access and concierge requests in one list, so that nothing waits.

Phase 2 · Screen: desk · Rules: R69 R70 · Client: T1 T2 T3 · Status: Not built · Waits for: door system of each building

- I start a request and mark it as done, and the tenant is told.
- Reception marks a visitor as arrived. The code then stops working.

### ADM-61 Contract requests from tenants

As a Leasing Manager, I want to answer renewal, size and move requests, so that good tenants stay.

Phase 2 · Screen: desk · Rules: R71 · Client: T4 · Status: Not built

- A request never changes the contract. My answer reaches the tenant.

### ADM-62 Shared spaces calendar

As an Operations Manager, I want to see the room bookings of all locations by hour, so that I can plan the day.

Phase 2 · Screen: rooms · Rules: R23 R74 · Client: A9 · Status: Not built

- The page shows bookings and how much each room is used. A branch manager sees their own branch.

### ADM-63 Meeting rooms and prices

As an Operations Manager, I want to add rooms with size, hours, photos and hourly price, so that tenants can book them.

Phase 2 · Screen: rset · Rules: R23 · Status: Not built · Waits for: hourly price of each room

- A room without a price cannot be booked. A new price applies to new bookings only.

### ADM-64 Suppliers

As an Operations Manager, I want suppliers with contract and response time, so that I see who keeps their promise.

Phase 2 · Screen: supp · Rules: R74 · Client: A10 · Status: Not built

- Kinds: cleaning, security, maintenance and IT.
- The average response comes from the supplier's own work orders and stands beside the agreed time.

### ADM-65 Buffet orders

As the employee at the buffet, I want to see new orders at once, so that I can deliver them.

Phase 2 · Screen: buff · Rules: R24 · Status: Not built · Waits for: Q20

- An order shows items, place, person and time, and moves from received to delivered.
- Charged items become a billing request.

### ADM-66 Hospitality by branch

As a Branch Manager, I want to set what my branch offers, so that tenants see a true menu.

Phase 2 · Screen: hosp · Rules: R24 R41 · Status: Not built · Waits for: what each branch offers

- Each item is included, charged with a price, or not offered. An item that is not offered is not sent to the tenant.

### ADM-67 Building information and announcements

As a Branch Manager, I want to keep hours, rules, emergency numbers, Wi-Fi and announcements up to date, so that tenants do not have to call.

Phase 2 · Screen: bset · Rules: R69 · Client: T6 · Status: Not built · Waits for: the details of each building

- Texts are in both languages. An announcement has a start and an end.

### ADM-68 Mail, events, surveys and offers

As a Customer Service employee, I want to add parcels, events, surveys and approved offers, so that tenants see them.

Phase 3 · Screen: news · Rules: R69 · Client: T9 · Status: Not built

- A parcel notifies its company. An event has a number of places. An offer appears only after approval.

## Reports and settings

### ADM-69 Reports

As Management, I want ten reports with the same filters, so that I can compare branches.

Phase 2 · Screen: rep · Rules: R26 R30 · Status: Not built · Waits for: whether Fill units count in occupancy

- Among them occupancy, units by status, leads by source, commissions, leasing and viewings, collections, maintenance response and contracts ending.
- Every total opens its records. Reports can be exported.

### ADM-70 WhatsApp numbers

As a Super Admin, I want to connect one number to each branch or mall, so that clients reach the right team.

Phase 1 · Screen: wanum · Rules: R36 · Status: Not built · Waits for: WhatsApp provider and numbers

- The assistant can be switched on or off for each number.

### ADM-71 Connected systems

As a Super Admin, I want to see whether each connection works, so that I can fix problems early.

Phase 1 · Screen: integ · Rules: R25 R26 R51 R52 · Status: Partly built · Missing: the page. A failed lead is shown and sent again in Leads

- HubSpot, Zoho Books, WhatsApp, Google, Meta and GA4, and the daily export show their state and last contact.
- A failed record shows the reason in plain words, the field to fix and "try again". Repeated failure alerts the person responsible.

### ADM-72 Keys for the units API

As a Super Admin, I want to make and cancel keys, so that only our own assistant reads our units.

Phase 1 · Screen: integ · Rules: R50 · Status: Not built

- A key is shown once. A cancelled key stops at once.
- Kit test: *Units API key*.

### ADM-73 Employees and roles

As a Super Admin, I want to invite employees and give them roles in a company or branch, so that each person sees their own work.

Phase 1 · Screen: roles · Rules: R27 R28 · Status: Partly built · Missing: invitation by email, second step shown

- A person can hold one or more roles in each branch, or in the whole company.
- Super Admin manages employees, and Management looks, as in the access table. Nobody changes their own role.
- Changing a role or removing access signs the person out at once. The last Super Admin cannot be removed.
- Kit tests: *Revoked person*, *Role limits*.

### ADM-74 Access for Fill owners and their leasing teams

As Management, I want to give and remove access for each Fill owner and each member of the owner's leasing team, so that every person sees only what belongs to them.

Phase 2 · Screen: roles · Rules: R27 R65 · Client: O10 · Status: Not built · Waits for: Q8

- The owner and each member of the leasing team have their own user. Nobody shares a sign-in.
- Access depends on the role (owner or leasing team), the building and the type of agreement.
- Accepting and refusing offers belongs to the owner. Management can give this permission to someone else, with an optional end date, and take it back.
- Removing access ends the open sessions at once.
- Every change is in the history: who, for whom, what and when. It works from the next request.

### ADM-75 Website content

As a Leasing Manager, I want to edit pages, services and proof figures, so that the website stays correct without a developer.

Phase 1 · Screen: cms · Rules: R24 R57 · Client: W8 W9 · Status: Not built

- Both languages are edited side by side, with a preview. Management approves before it goes live.
- Figures, logos and testimonials stay hidden until they are approved.

### ADM-76 History of changes

As Management, I want to see who changed what and when, so that every decision can be traced.

Phase 1 · Screen: hist · Rules: R27 R29 · Status: Partly built · Missing: the page. Every change is already recorded

- Filters by person, record and date. Old and new values are shown. Nobody can change the history.

### ADM-77 New buildings

As Management, I want to follow buildings under negotiation, so that no opportunity is forgotten.

Phase 3 · Screen: pipe · Rules: R75 · Client: A11 · Status: Not built

- Each has stage, area, proposed agreement, next step and responsible person. Only Management opens the page.

### ADM-78 Fit-out projects

As an Operations Manager, I want budget beside actual cost, so that I see an overrun early.

Phase 3 · Screen: fit · Rules: R75 · Client: A12 · Status: Not built

- A project has steps, contractor, planned finish, budget and costs. An overrun is marked at once.

### ADM-79 Admin on a phone

As an employee in a building, I want my daily tasks on a phone, so that I do not return to my desk.

Phase 1 · Screen: view, aunit, work, inap · Rules: R65 · Status: Partly built · Missing: work orders and approvals

- Viewings, unit lookup, work orders and approvals work on a phone.
- Contracts, settlements, collections, reports and settings say that they open on a tablet or computer.

### ADM-80 Agreed values as settings

As Management, I want to change limits and periods myself, so that a new rule needs no new release.

Phase 1 · Screen: sets · Rules: R09 R54 R59 R60 R66 R68 · Client: W2 · Status: Partly built · Missing: the page. The large-space limit is a setting of the server

- Among them: large space from 500 m², reservation of 7 days, repair limit, who decides discounts, waivers and exceptions, deposit and commission periods.
- A change is in the history and does not alter what was signed before.
