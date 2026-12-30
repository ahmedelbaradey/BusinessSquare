# Changes, questions and open values

Written on 29 December 2026, and changed on 30 December 2026, from the client's message, the developer handoff, the prototype, the design pages and the kit.

## 1. Changes from the client's message

The first lines of the message are cut off in the screenshots, and the linked document could not be opened (Q1). The message mentions items by code. Codes that appear only in the linked document, such as W1, W4 to W10 and the T items, still have to be compared with these stories.

| Code | Change | Replaces | Stories |
|---|---|---|---|
| W2 | Large spaces start at 500 m² | 100 m² in R54 | WEB-03, ADM-80 |
| W3 | Two new area steps: 500 to 1,000 m², and more than 1,000 m² | "Over 500 m²" | WEB-06, WEB-07 |
| W11 | A fourth delivery level: Core & Shell | Three levels in R40 | WEB-08, WEB-15, ADM-06, OWN-20 |
| W12 to W18 | New design for the homepage and the unit page, Arabic and English, desktop and phone. Admin and the portals keep their look | The homepage and unit page of the prototype | WEB-01, WEB-10 |
| A4 | A Sales Employee sees only the WhatsApp conversations of their own clients | Not stated clearly before | ADM-21, ADM-22 |
| A13 | Contracts in Arabic and English, linked to the unit. The client asked for Google Drive. They are kept in the platform instead (section 2) | New | ADM-35, SYS-06 |
| O10 | One dashboard and one back end. Each person has a user with permissions, which Management gives and removes. Only the owner accepts or refuses an offer, unless Management gave that permission to someone else | R44, and the access table, where only Super Admin manages roles | ADM-73, ADM-74, OWN-22, OWN-23, SYS-05 |
| – | "No commission for tenants", in Arabic "بدون عمولة على المستأجر" | "Tenants pay no fee to Business Square" (R53) | WEB-10 |
| – | Premium and Standard are removed | R47, R78 | WEB-21, OWN-20 |

## 2. Decided on 30 December 2026

| Question | Decision |
|---|---|
| Q9, Google Drive | Not used. All contracts, agreements and other documents are stored in the platform. This differs from the client's item A13, so the client has to be told |
| Q13, billing requests | They get a page in phase 1: [Billing requests](6-added-pages.md) |
| Q17, pages that nobody drew | They are added. 14 pages are described in [6-added-pages.md](6-added-pages.md) and drawn in [index.html](index.html) |

## 3. Questions to answer

Each has a recommendation. If you agree, "yes to all" is enough.

### Needed for the website

**Q1. The linked document.** We cannot open it. Please share it with this account, or put a copy in the `docs` folder: the text, and the pictures of the tab "Website design". *Holds up WEB-01 and WEB-10.*

**Q2. A unit of exactly 500 or 1,000 m².** The old test puts exactly 500 m² under "200 to 500". From now on 500 m² is large.
Recommendation: exactly 500 belongs to "500 to 1,000", and so does exactly 1,000. The filter and the large section then agree.

**Q3. The name of the second section.** It is called "Small private offices". With the new limit, a space of 450 m² would appear under that name.
Recommendation: call it "Other spaces" ("مساحات أخرى").

**Q4. The other website pages.** The new design covers two pages. Locations, services, virtual office, owners, about and the forms have only the old look.
Recommendation: they take the header, footer, colors and type of the new design, and keep the content of the prototype.

**Q5. Core & Shell.** How is it written in Arabic? And may such a unit be published, although it is not finished?
Recommendation: yes. "Ready" means ready to hand over at its own delivery level.

**Q10. Without Premium and Standard.** Does anything replace them?
Recommendation: no. "Managed by Business Square" already shows which buildings you run.

### Needed for access and Fill

**Q6. Who manages users?** The access table says Super Admin manages employees and roles, and Management only looks. The client now says that Management gives and removes permissions.
Recommendation: Management gives and removes permissions. Super Admin keeps the technical settings. Nobody can change their own permissions, because Management also approves offers and commissions.

**Q7. "One dashboard" for Fill.** Does the owner work inside Admin, or in an own view with the same sign-in?
Recommendation: one sign-in and one back end, but an own view for owners. Admin holds price ranges and names that an owner must never receive.

**Q8. Who may answer for an owner?** Someone on the owner's side, or also an employee of Business Square?
Recommendation: both, if Management allows it. An employee who prepared or approved the offer cannot also accept it for the owner. The answer always shows who gave it.

**Q12. Fill before phase 2.** Offers and contracts come in phase 1, but registering a client and the owner's portal come in phase 2. Will you let Fill units before then?
Recommendation: if yes, move registration (ADM-42) and the recorded answer (ADM-44) to phase 1. If not, drop ADM-44.

### Needed for contracts and pages

**Q11. Sales and the price range.** The access table says Sales does not see it. The offer page shows it, and a refused offer names it.
Recommendation: Sales sees the range only inside an own offer.

**Q14. Handover.** A unit becomes occupied only after the handover, which phase 1 needs. The report with photos is in phase 2.
Recommendation: a simple confirmation by both sides in phase 1 (ADM-37), and the full report in phase 2 (ADM-59).

**Q18. New units from landlords.** The Leasing Manager may approve them, but only Management may set the price range that comes first.
Recommendation: Management sets the range, and then either of them can approve.

**Q19. One contract, several units.** The discovery document allows it. The data structure has one unit for each contract.
Recommendation: allow several units in one contract. Changing it later is expensive.

**Q20. Who works on the added pages?** The access table has no line for billing requests, agreed values, room prices, building information or buffet orders. "Buffet employee" is not a role either.
Recommendation: as written under "Who" in [6-added-pages.md](6-added-pages.md). The employee at the buffet gets the role Customer Service in that branch.

### Scope

**Q15. The owner's account page** is listed for phase 1, but the portal is in phase 2.
Recommendation: phase 2.

**Q16. Contract requests from tenants.** The screen list opens them to every employee, who may not see the contract.
Recommendation: only the company administrator.

## 4. Changes we would adjust

The client asked for any change that does not suit, with the reason. We would keep all of them, and adjust four:

| Change | Reason | Adjustment |
|---|---|---|
| W2, large from 500 m² | Offices of 100 to 499 m² would be called small | A new name for the second section (Q3) |
| A13, contracts on Google Drive | Anyone with access to the folder goes around the permissions, and downloads leave no record | Keep contracts in the platform. Decided |
| O10, Management gives permissions | The same people approve offers, commissions and settlements. They could give themselves a right and use it | Nobody changes their own permissions, and every change is recorded (Q6) |
| O10, someone else answers for the owner | An employee could approve an offer and also accept it for the owner | Not the person who prepared or approved it, and the owner is told (Q8) |

## 5. What the client asked for before the start

| Item | State |
|---|---|
| Table of roles, what each sees and does | Ready: [roles.md](roles.md). It changes with the answers to Q6, Q8 and Q11 |
| Changes that do not suit, with the reason | Ready: section 4 |
| Time and cost of each phase | To be calculated again with the 14 added pages, and after Q1 |
| Monthly costs: hosting, WhatsApp, licences | Open. Needs current prices and the choice of a WhatsApp provider |
| Why Looker Studio, Google Workspace, Meta and GA4, and the cost of each | The use is below. The cost is open |

What each service is for in this project:

- **Google Workspace:** employees sign in with their company account. Without it, employees need passwords. Its Drive is not used.
- **GA4:** shows how visitors use the website and which advert brought them.
- **Meta:** tells the adverts on Facebook and Instagram which visits became requests. Without it, the adverts cannot improve by themselves.
- **Looker Studio:** charts for Management from a daily export. The dashboard and the reports in Admin already show the main figures, so this one can wait.

## 6. Values only Business Square can give

From the kit. None of them is guessed. Two are already decided: a repeated request joins the open deal, and all data stays in one database with access checked on every request.

| Needed | From | Holds up |
|---|---|---|
| How a Sales Employee chooses a unit without the unit list | Management | ADM-28 |
| Lowest and highest price of each unit | Management | ADM-11, ADM-28 |
| Tax rates, when each applies, whether prices include tax | Accountant and lawyer | ADM-33, ADM-39 |
| Commission rates, how they are calculated and when due | Management and Finance | ADM-40 |
| HubSpot access and field names, and whether its plan can move stages by rule | HubSpot administrator | SYS-08 |
| Zoho Books access | Finance | SYS-09 |
| WhatsApp provider, its cost, and the number of each branch | Business Square | WEB-16, ADM-21, ADM-70, SYS-10 |
| Google Sheets, BigQuery or a direct connection | Technical lead | SYS-12 |
| Consent for GA4 and Meta | Lawyer | WEB-23 |
| Personal data, consent wording, how long data is kept | Lawyer | WEB-24 |
| Number of locations, total area, client logos | Management | WEB-04 |
| Photographs, addresses and facilities | Business Square | WEB-09, ADM-09 |
| Meeting rooms and virtual offices: price or by request | Management | WEB-14, WEB-18 |
| What each branch offers, includes and charges | Branch managers | WEB-18, ADM-66, TEN-08 |
| File types and size limits | Technical lead | ADM-09 |
| Which language of a contract counts, if the two differ | Lawyer | ADM-35 |
| Check of the Arabic texts | Business Square | All pages |
| Electronic invoicing duties | Accountant | SYS-09, TEN-16 |
| Whether each landlord needs a Fill agreement, or the listing terms are enough | Management and lawyer | OWN-20 |
| Text of the listing terms, and how they are signed | Lawyer | OWN-20 |
| Who prepares the contract between a Fill owner and the tenant | Lawyer | ADM-45, OWN-24 |
| How long a Fill owner has to answer | Management | ADM-43, OWN-22 |
| Whether Fill units count in occupancy | Management | ADM-69 |
| Door system for visitor codes and cards | Operations | ADM-60, TEN-11, TEN-12 |
| Hourly price of each meeting room | Operations | ADM-63, TEN-03 |
| Hours, rules, emergency numbers and Wi-Fi of each building | Branch managers | ADM-67, TEN-17 |
| Effect of the changes on cost and time | Technical lead | The start |

## 7. Where the documents differ

The handoff wins, as the kit says. The client's message is newer and wins over the handoff.

| Point | Used in the stories |
|---|---|
| A Sales Employee registers a Fill client (UX design), or only the Leasing Manager may (access table) | The Leasing Manager, ADM-42 |
| Finance approves a settlement (discovery), or Management publishes it (R20) | Management publishes, ADM-50 |
| The kit's copy of the handoff and the newest page | The same, except icons for the two labels in R78 |
