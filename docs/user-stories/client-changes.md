# Business Square platform: changes to the prototype

The client's document of 28 December 2026, as received on 30 December 2026. The wording is the client's and is not edited here. What was decided afterwards, and where a later message differs, is in [changes-and-questions.md](changes-and-questions.md).

The clickable prototype is approved as the base. Please apply the changes below to it. Anything not listed here stays as you built it.

## 1. Website

The website must speak to large companies first. Today the text, photos and filters suggest small furnished offices.

### Homepage message

| | English | Arabic |
|---|---|---|
| Headline | Office space sized to your company, in prime locations | مساحات إدارية على مقاس شركتك، في أهم المواقع |
| Text below it | From a private office to full floors. Finished, furnished or fully serviced, as you need. | من مكتب خاص لحد أدوار كاملة. متشطبة أو مفروشة أو بخدمات كاملة، حسب طلبك. |
| Main button | Tell us what you need | قولنا محتاج إيه |
| Slogan | We Operate Growth | Keep in English |

### Changes

| No. | Change | Details |
|---|---|---|
| W1 | Space request form | Opens from the main button. Fields: area, location, number of employees, delivery level, move-in date, name, phone and company. It creates a lead in HubSpot. |
| W2 | Large spaces first | Show large spaces at the top of the homepage and the search results. Large means 500 m² or more. Put everything under 500 m² in its own section, “Smaller offices and spaces”. |
| W3 | Area filter | Under 100 m², 100 to 200 m², 200 to 500 m², 500 to 1,000 m², over 1,000 m². |
| W4 | “Managed by Business Square” badge | Shown on the building card, the building page and its units. Switched on per building in Admin. |
| W5 | Building service icons | Shown under the badge: business centre, concierge, meeting rooms, hospitality. Each icon is switched on per building, only when the service exists there. |
| W6 | Filter for managed buildings | “Managed by Business Square” becomes a search filter. |
| W7 | Services page | Add Concierge and Business centre. |
| W8 | About page | Replace the text about small and medium companies. It should cover companies of all sizes, large ones first. |
| W9 | Proof on the homepage | Add places for the number of locations, the total area and client logos. Keep them hidden until we send approved content. |
| W10 | Photos | Replace the sample photos with ours before launch. |
| W11 | Core & shell | Add it as a fourth delivery level, beside Fully finished, Furnished and Serviced. It appears in the search filter, the space request form, the unit pages and Admin. |

### Look of the website

The approved design is in the tab Website design. It shows the homepage and the unit page in Arabic and English, on a computer and a phone. Apply the same look to the other website pages. Admin and the portals keep their current look. Building names, units, prices, handover times and photos in the design are samples.

| No. | Change | Details |
|---|---|---|
| W12 | First screen | The slogan, headline and buttons on a white background, then a clear full-width building photo with no colour layer. The search sits in a white box at the bottom of the photo. It replaces the red background and the photo inside the logo shape. |
| W13 | Use of red | Red for the main buttons and one band for property owners. White and navy for the rest. |
| W14 | Space rows and cards | On the homepage, large spaces appear as rows, with the area as the largest text, then type, location, price and a photo. Smaller spaces and the search results use photo cards. The managed badge sits under the location. The service icons move from the cards to the building and unit pages. |
| W15 | Unit page | The delivery levels offered for the unit appear side by side, each with its price per m² and handover time. Choosing one updates the price card, which shows the total monthly price and stays visible while scrolling. |
| W16 | Shorter homepage | Remove the photo gallery and “How it works”. Follow the order of sections in the design. |
| W17 | Spacing and corners | More white space, square corners on buttons, photos and boxes, and thin lines between rows. No shadows. |
| W18 | Arabic and English | Arabic runs right to left and English left to right, with the same layout mirrored. Alexandria for Arabic. Jost for English titles and area numbers, and Montserrat for English text. |

The badge and service icons never appear on Fill buildings, because Business Square has no team there. “Request a viewing” stays on every unit.

## 2. Owner portal

Fill owners keep using the Owner Portal, as you built it. The Fill journey now stops when the offer is accepted, so it needs an ending.

### Fill agreements

| No. | Change | Details |
|---|---|---|
| O1 | Signed contract | After the owner accepts an offer, Business Square or the owner uploads the signed contract. The unit then becomes Leased. |
| O2 | Automatic commission | The signed contract creates the commission, using the terms stored in the agreement. It appears in Admin and in the owner’s Commissions page. |
| O3 | Two commission rules | Each agreement stores one rule for contracts longer than a year and one for contracts of a year or less. |
| O10 | Users and permissions for Fill | One dashboard and one back end for all owners. The owner and each member of the owner’s leasing team have their own user. Business Square Management gives and removes access in Admin. Permissions depend on role, building and agreement type, and the server enforces them. The leasing team sees offers and updates units. Only the owner accepts or refuses an offer, unless Management gives that permission to someone else. |

### Management agreements

| No. | Change | Details |
|---|---|---|
| O4 | Approval requests | The owner approves or rejects repairs above a set cost, fit-out changes, signage and early termination. Every answer is saved with its date and time. |
| O5 | Unit condition | Maintenance on the owner’s units: number, type, cost and who pays. |
| O6 | Contract dates | Lease start and end for each unit, with an alert 90 days before it ends. Tenant names stay hidden. |
| O7 | Security deposits | The deposit held for each unit. |
| O8 | Handover reports | Move-in and move-out reports with photos, ready to download. |

### Listing results

| No. | Change | Details |
|---|---|---|
| O9 | Results per unit | Views, clicks, enquiries and viewings over time. Shown to management and Fill owners. |

Owners who lease their building to us see none of O4 to O9. Their view stays as it is.

## 3. Admin

| No. | Change | Details |
|---|---|---|
| A1 | Leads by source on the dashboard | Website, WhatsApp, campaign, broker, referral and walk-in. |
| A2 | Cost by source | Cost per lead and cost per signed deal, for each campaign. |
| A3 | Alerts on the dashboard | Leads not contacted within 2 hours, overdue rent, late maintenance, contracts ending in 90 days, and waiting approvals. |
| A4 | View by role | Show Admin as a Sales Employee, Leasing Manager, Branch Manager, Finance and Management. A Sales Employee sees only their own leads, viewings, offers and commissions. |
| A5 | Building services | Switch the managed badge and each service on or off per building. This controls W4 and W5. |
| A6 | Back-to-back check | For each building we lease and re-let, show the owner’s contract beside the tenant’s contract. Flag any difference in end date, yearly increase or termination terms. |
| A7 | Security deposits | Every deposit held, by tenant and unit, with the date it is due back. |
| A8 | Internal approvals | Discounts, fee waivers and contract exceptions go to the right manager. |
| A9 | Shared spaces calendar | Bookings and use of meeting rooms across all locations. |
| A10 | Suppliers | Cleaning, security, maintenance and IT suppliers, with contracts and response times. |
| A11 | New buildings pipeline | Buildings under negotiation: stage, area, proposed agreement, next step and responsible person. |
| A12 | Fit-out projects | Budget against actual cost, timeline and contractor. |
| A13 | Contracts in Arabic and English | Each contract is in Arabic and English, saved on Google Drive and linked to its unit. |

## 4. Tenant portal

Each service appears only when it is switched on for that building.

| No. | Change | Details |
|---|---|---|
| T1 | Visitors | Register a visitor in advance. The visitor gets a QR code or message, and reception is notified. |
| T2 | Access | Request, replace or cancel staff access cards, visitor parking, and after-hours access or air conditioning. |
| T3 | Concierge | Send a concierge request and follow its status. |
| T4 | Contract requests | Request a renewal, a larger or smaller space, or a move to another location. Alert 90 days before the contract ends. |
| T5 | Account | Statement of account, receipts, e-invoices and deposit status, to view and download. |
| T6 | Building information | Opening hours, emergency numbers, house rules, Wi-Fi details and announcements. |
| T7 | Rate the repair | The tenant rates the work when a request closes. |
| T8 | Staff permissions | The company administrator chooses who can book, order, send requests or see invoices. |
| T9 | Later additions | Mail and parcel alerts, move-in and move-out checklists, short surveys, events and offers. |

## 5. Phases

Please prepare the data structure for all phases now, and build the screens in this order.

| Phase | Screens | Changes from this file |
|---|---|---|
| 1. Launch | Website and Admin for units, price ranges, leads, WhatsApp, viewings, offers, contracts, brokers, commissions and tax | W1 to W18, A1 to A5, A8, A13 |
| 2. Portals | Owner Portal, including Fill, and Tenant Portal | O1 to O10, T1 to T8, A6, A7, A9, A10 |
| 3. Growth | Further tools | A11, A12, T9 |

## 6. What stays as it is

- HubSpot for leads and deals, and Zoho Books for invoices and payments.
- One WhatsApp number and chatbot for each branch.
- The Leasing Manager receives and assigns all leads.
- Price ranges, broker and employee commissions, and tax by type of use.
- In Fill, the client’s name appears to the owner after Business Square registers the client.
- Tenants view and download invoices. Online payment is not part of this version.
- The periods and limits in the prototype, such as the 7-day reservation, stay as editable settings. We will confirm the values before launch.
