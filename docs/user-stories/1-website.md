# Website stories

Everyone can open the website, without an account. All of it is phase 1.
How to read a story, and what every story must also meet: [README](README.md). Questions (Q1, Q2 …): [changes-and-questions](changes-and-questions.md).

## Home

### WEB-01 Homepage in the new design

As an office seeker, I want a homepage that shows what Business Square offers, so that I can decide quickly whether to look further.

Phase 1 · Screen: home · Rules: R01 R24 R55 R56 · Client: W12 W13 W14 W15 W16 W17 W18 · Status: Not built · Waits for: Q1

- The page follows the new design approved by the client, in Arabic and English, on desktop and phone. It replaces the homepage of the prototype.
- The content the kit asks for is present unless the new design removes it: main message, search, large spaces, locations, smaller spaces, services, how it works, and the invitation to building owners.
- "Tell us what you need" opens the space request (WEB-15). WhatsApp opens the branch chooser (WEB-16).
- Only published units appear. No testimonial appears until a real, approved one exists.
- With no published unit, the page says that new spaces are coming and invites the visitor to leave a number.

### WEB-02 Search from the homepage

As an office seeker, I want to choose city, area and delivery level on the homepage, so that the list opens with my choices already applied.

Phase 1 · Screen: home · Rules: R01 R54 · Status: Not built

- The choices are the same as the filters on the list (WEB-06).
- "Find a space" opens the list filtered, and the address of the page holds the choices.

### WEB-03 Large spaces first

As a large company, I want large spaces shown first, so that I do not search through small offices.

Phase 1 · Screen: home, locs · Rules: R54 · Client: W2 · Status: Partly built · Missing: the limit is still 100 m² · Waits for: Q2 Q3

- A space is large from **500 m²**. The kit said 100 m². The limit is a setting.
- Large spaces come first, from the largest down. The other spaces follow in their own section.
- Units of 620, 520, 320 and 45 m² appear as 620, 520, then a separate section with 320 and 45.
- Kit test: *Large first*, with the new limit.

### WEB-04 Company figures only after approval

As Management, I want the number of locations, the total area and client logos hidden until we approve them, so that the website never shows an unconfirmed claim.

Phase 1 · Screen: home, about · Rules: R57 · Status: Not built

- Without approval the places take no room on the page. No sample figure is ever shown.
- After approval in Admin (ADM-75) they appear in both languages.

## Finding a space

### WEB-05 List of available spaces

As an office seeker, I want to see every space I could rent, so that I can compare them.

Phase 1 · Screen: locs · Rules: R01 R02 R53 R78 · Status: Partly built · Missing: prices, delivery level, spaces with a known free date

- Each card shows photo, area, building, floor, delivery level, price or "Price on request", and availability.
- The page says how many spaces are available now and how many open later.
- A unit that is taken in Admin leaves the list at the next load.
- Under the list, the visitor can ask for a space that is not listed, a meeting room or a virtual office.
- Nothing found: the page says so, offers to clear the filters and offers the space request.
- Kit test: *Unit leased in Admin*.

### WEB-06 Filter the list

As an office seeker, I want to filter by city, area, delivery level and managed buildings, so that I only see spaces that suit us.

Phase 1 · Screen: locs · Rules: R02 R40 R54 R56 · Client: W3 W11 · Status: Partly built · Missing: delivery level (started), managed buildings

- Filters apply at once on desktop and through one button on a phone.
- Each active filter can be removed on its own. The filters stay in the page address, so a list can be shared.
- No filter reveals a price that is hidden behind "Price on request".

### WEB-07 New area steps

As a large company, I want area steps that fit large spaces, so that I can go straight to our size.

Phase 1 · Screen: locs, home · Rules: R54 · Client: W3 · Status: Partly built · Missing: the two new steps · Waits for: Q2

- The steps are: under 100 m², 100 to 200 m², 200 to 500 m², **500 to 1,000 m²** and **more than 1,000 m²**.
- A unit appears under one step only, also when its area is exactly on a limit.
- Kit test: *Area filter edges*, with the new steps.

### WEB-08 Delivery level, with Core & Shell

As an office seeker, I want to know how a space is delivered, so that I can plan fit-out cost and time.

Phase 1 · Screen: locs, unit, home, space · Rules: R40 · Client: W11 · Status: Started · Missing: Core & Shell · Waits for: Q5

- There are four levels: **Core & Shell**, fully finished, furnished and serviced. Every unit has one.
- The level shows on the card and the unit page, and can be chosen in the filter and in the space request.

### WEB-09 Location page

As an office seeker, I want a page for each building, so that I can judge the location before I visit.

Phase 1 · Screen: loc · Rules: R01 R32 R56 R78 · Status: Not built

- The page shows real photos of this building, address, map, directions, confirmed facilities and its published units.
- A facility appears only when it is confirmed for this building.
- "Managed by Business Square" and the service icons follow WEB-21.
- A full building says "Fully occupied" and offers to contact the visitor when an office opens.

## One space

### WEB-10 Unit page in the new design

As an office seeker, I want all facts of a space on one page, so that I can decide to visit it.

Phase 1 · Screen: unit · Rules: R01 R32 R40 R53 R56 R78 · Client: W12 W13 W14 W15 W16 W17 W18 · Status: Partly built · Missing: the new design, price, delivery level, badge, WhatsApp, new wording · Waits for: Q1

- The page follows the new design approved by the client, in both languages, on desktop and phone.
- It shows photos, floor plan, area, floor, building, delivery level, price or "Price on request", availability and similar offices.
- It says **"No commission for tenants"**, in Arabic **"بدون عمولة على المستأجر"**. The sentence "Tenants pay no fee to Business Square" is gone.
- "Request a viewing" is on every available unit.
- Photos can be moved by swipe, buttons and arrow keys, never move by themselves, and work from right to left in Arabic.

### WEB-11 A space that is already taken

As a visitor with an old link, I want to know that the office is taken and see similar ones, so that my visit is not wasted.

Phase 1 · Screen: unit · Rules: R03 · Status: Built

- The link keeps working. It says the office is no longer available and shows similar units.
- The answer does not tell a taken unit from a unit that never existed.
- Kit test: *Taken unit*.

### WEB-12 Price or "Price on request"

As an office seeker, I want to see a starting price where there is one, so that I do not ask about spaces outside our budget.

Phase 1 · Screen: unit, locs, home · Rules: R02 R33 · Status: Not built · Missing: every unit says "Price on request" for now

- Each unit shows "From EGP … a month" or "Price on request", as chosen in Admin (ADM-12).
- The lowest and highest price used by Sales never leave the server.
- Kit test: *Range stays inside*.

### WEB-21 Availability label and managed badge, without classes

As an office seeker, I want one clear label on each unit, so that I know if I can rent it.

Phase 1 · Screen: home, locs, loc, unit, req · Rules: R47 R56 R78 · Client: remove Premium and Standard · Status: Partly built · Missing: badge, service icons, free date, reserved label · Waits for: Q10

- **Premium and Standard appear nowhere**, on any product. This replaces part of R47 and R78.
- The availability label stays: Available, From a date, Reserved, Occupied or Leased. It has a word and an icon, and is the same on every page.
- "Managed by Business Square" shows only when it is switched on for the building. Service icons show only while the badge is on and the service exists there.
- Neither ever appears on a Fill building.
- Kit tests: *Same labels everywhere*, without the class. *Badge on Fill*.

## Asking

### WEB-13 Request a viewing

As an office seeker, I want to ask for a viewing with my name and phone only, so that it takes less than a minute.

Phase 1 · Screen: req · Rules: R03 R04 R05 R06 R07 · Status: Built

- The unit code is filled in by itself. Company, email, team size, move-in date, contact method and notes are optional.
- Egyptian mobiles and international numbers are accepted, also typed with Arabic digits.
- Mistakes are marked at the field, and nothing typed is lost. A second tap does not send twice.
- The visitor gets a reference number, also while HubSpot is unavailable.
- Kit tests: *Request reaches Admin*, *Same phone twice*.

### WEB-14 General contact and service enquiry

As a visitor without a unit in mind, I want to contact Business Square, so that I can ask about a meeting room, a day office or a service.

Phase 1 · Screen: req · Rules: R04 R06 R07 R53 · Status: Not built

- Without a unit, the form also offers space type, size and monthly budget, all optional.
- The request appears in Leads with what the visitor asked about.

### WEB-15 Ask for a space that is not listed

As a large company, I want to describe the space we need, so that Business Square can look for it.

Phase 1 · Screen: space · Rules: R04 R06 R07 R53 R55 · Client: W11 · Status: Started

- Eight fields: area, location, number of employees, delivery level, move-in date, name, phone and company. Only name and phone are required.
- The visitor gets a reference number and reads what happens next.
- The request reaches the Leasing Manager as a lead without a unit.

### WEB-16 WhatsApp to the right branch

As an office seeker, I want to open WhatsApp from a unit, so that I can ask without filling in a form.

Phase 1 · Screen: home, loc, unit, req, space · Rules: R05 R36 R48 · Status: Not built · Waits for: WhatsApp provider and the number of each branch

- On a unit or building, the number of that branch or mall opens, and the message holds the unit code and name.
- Without a unit or building, the visitor chooses a branch first.
- If WhatsApp is unavailable, the form still works.
- Kit test: *WhatsApp in two malls*.

## Other pages

### WEB-17 Services

As an office seeker, I want to see which services exist, so that I know what comes with an office.

Phase 1 · Screen: serv · Rules: R24 · Status: Not built · Waits for: Q4

- Only services switched on in Admin appear. Each has a short text and "Ask about a service".
- With none switched on, the page says that services will be listed soon.

### WEB-18 Virtual office

As a small company, I want to know what a virtual office is and where I can get one, so that I can ask for it.

Phase 1 · Screen: virt · Rules: R24 R39 · Status: Not built · Waits for: Q4, what each branch offers, and price or "by request"

- The page explains the service and shows the confirmed services of each branch.
- "Ask about a virtual office" sends an enquiry that is marked as such in Leads.

### WEB-19 For property owners

As a building owner, I want to see how I could work with Business Square, so that I can register my building.

Phase 1 · Screen: owners · Rules: R04 R06 · Status: Not built · Waits for: Q4

- The page shows four ways: management, lease, revenue sharing and Fill. It promises no income.
- Name and phone are required. City and approximate area are optional.
- The registration reaches Business Square and the owner sees a confirmation.

### WEB-20 About

As a visitor, I want to read who Business Square is, so that I can trust it with our office.

Phase 1 · Screen: about · Rules: R57 · Status: Not built · Waits for: Q4

- The page shows the company text, vision, mission and locations in both languages.
- Business Square checks the Arabic text before launch.

### WEB-24 Privacy and terms

As a visitor, I want to read what happens with my details, so that I can decide to send them.

Phase 1 · Screen: priv · Rules: R04 · Status: Not built · Waits for: the lawyer's text

- Every form links to the page. No invented legal text goes live.

## Behind the pages

### WEB-22 Arabic and English

As a visitor, I want the website in my language, so that I understand everything.

Phase 1 · Screen: home, locs, loc, unit, serv, virt, owners, about, req, space · Rules: R04 · Status: Partly built · Missing: the pages that do not exist yet

- Each page has an Arabic and an English address, linked to each other for search engines.
- The first visit follows the browser's language, and Arabic when it is unclear. The switch keeps the visitor on the same page.
- Arabic runs from right to left, and codes, phones and amounts stay readable.
- Kit tests: *Arabic on a phone*, *Arabic parity*.

### WEB-23 Know which campaign brings clients

As Management, I want to know which advert a request came from, so that we spend on what works.

Phase 1 · Screen: home, locs, unit, req, space · Rules: R48 · Status: Partly built · Missing: events to GA4 and Meta · Waits for: the lawyer's consent text, GA4 and Meta accounts

- The campaign of the first visit stays with the visitor and arrives with the lead.
- Four events go to GA4 and Meta: unit view, WhatsApp click, form sent and viewing requested. They start only as the approved consent text allows.
- Name, phone and email never go to GA4.
- Kit test: *Tagged ad link*.
