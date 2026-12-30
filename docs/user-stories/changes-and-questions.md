# Changes, questions and open values

Written on 29 December 2026, and changed on 30 December 2026. Sources: the client's document of 28 December ([client-changes.md](client-changes.md)), the client's message of 29 December, the developer handoff, the prototype and the kit.

## 1. What the client's document and message change

The document has 50 numbered changes, and each one has a story. Most were already in the kit. This table holds only what differs from the kit or the prototype.

| Code | Change | Replaces | Stories |
|---|---|---|---|
| **W15** | **A unit can offer several delivery levels, each with its own price per m² and handover time.** The visitor chooses one and sees the total for a month | One level and one price for each unit (R40, R33) | WEB-08, WEB-10, WEB-12, ADM-06, ADM-11, ADM-12, ADM-28, OWN-20 |
| W2 | Large spaces start at 500 m². The rest is called "Smaller offices and spaces" | 100 m² in R54, and "Small private offices" | WEB-03, ADM-80 |
| W3 | Two new area steps: 500 to 1,000 m², and more than 1,000 m² | "Over 500 m²" | WEB-06, WEB-07 |
| W11 | A fourth delivery level: Core & Shell | Three levels in R40 | WEB-08, WEB-15, ADM-06, OWN-20 |
| W12 to W14 | White first screen with one full-width photo. Red only for main buttons and one band. Large spaces as rows, and service icons no longer on cards | The red homepage of the prototype | WEB-01, WEB-05, WEB-21, WEB-25 |
| W16 | No photo gallery and no "How it works" on the homepage | Both sections of the prototype | WEB-01 |
| W17, W18 | Square corners, thin lines, no shadows, and the fonts for each language. The same look on every website page. Admin and the portals keep theirs | Rounded corners of the kit's design | WEB-22, WEB-25 |
| – | Homepage headline "Office space sized to your company, in prime locations", with a new text below it | The English wording of the prototype | WEB-01 |
| O10 | The owner and each member of the owner's leasing team have their own user. Management gives and removes access. Only the owner answers an offer, unless Management gave that permission to someone else | R44, and one user for each owner | ADM-74, OWN-22, OWN-23, OWN-29, SYS-05 |
| A13 | Contracts in Arabic and English, linked to the unit. The client asked for Google Drive. They are kept in the platform instead (section 2) | New | ADM-35, SYS-06 |
| – | The data structure for all three phases is prepared now | Not stated before | SYS-17 |
| Message, A4 | A Sales Employee sees only the WhatsApp conversations of their own clients | Not stated clearly before | ADM-21, ADM-22 |
| Message | "No commission for tenants", in Arabic "بدون عمولة على المستأجر" | "Tenants pay no fee to Business Square" (R53) | WEB-10 |
| Message | Premium and Standard are removed | R47, R78 | WEB-21, OWN-20 |

## 2. Decided

| Question | Decision | By |
|---|---|---|
| Q2, a unit of exactly 500 or 1,000 m² | Both belong to "500 to 1,000". Large is "500 m² or more", and the last step is "over 1,000" | W2, W3 |
| Q3, name of the second section | "Smaller offices and spaces". The Arabic name still needs a check | W2 |
| Q4, the other website pages | They take the new look and keep their content | "Look of the website" |
| Q6, who manages users | Management for Fill owners and their teams. Employees stay with Super Admin, as in the access table, because the document changes only Fill | O10 |
| Q7, "one dashboard" for Fill | Owners keep the Owner Portal. All owners share one portal and one back end | Section 2, O10 |
| Q9, Google Drive | Not used. All documents are stored in the platform. This differs from A13, so the client has to be told | You, 30 December |
| Q10, after Premium and Standard | Nothing replaces them. The approved card has no class | W14 |
| Q13, billing requests | They get a page in phase 1: [Billing requests](6-added-pages.md) | You, 30 December |
| Q15, the owner's account page | Phase 2, with the Owner Portal | Section 5 |
| Q17, pages that nobody drew | 14 pages are added: [6-added-pages.md](6-added-pages.md), drawn in [index.html](index.html) | You, 30 December |

## 3. Questions to answer

Each has a recommendation. If you agree, "yes to all" is enough.

### Needed for the website

**Q1. The pictures of the design.** The text of the document is here. The pictures of its tab "Website design" are not, and the text refers to them for the order of the homepage sections. Please save the four pictures, homepage and unit page on a computer and a phone, in the `docs` folder. *Holds up WEB-01, WEB-10 and WEB-25.*

**Q5. Core & Shell in Arabic.** How should it be written?
Recommendation: "Core & Shell" in English letters, with "بدون تشطيب داخلي" next to it.

**Q21. The price range with several delivery levels.** Management sets one lowest and one highest price for each unit. A furnished office and the same office as Core & Shell do not cost the same.
Recommendation: a range for each level that the unit offers. With one range, a Core & Shell price would allow a furnished office to go far too cheap. *Holds up ADM-11, ADM-12 and ADM-28.*

**Q22. The total monthly price.** Is the price per m² a price for a month? Does the total include tax and service charges? And may a level still say "Price on request"?
Recommendation: for a month, area times price, with "before tax" beside it until the accountant decides. "Price on request" stays possible for each level, and the price card then shows no total. *Holds up WEB-10 and WEB-12.*

### Needed for Fill

**Q8. Who may answer for an owner?** The document says "someone else". Is that only someone in the owner's leasing team, or also an employee of Business Square?
Recommendation: both, if Management allows it. An employee who prepared or approved the offer cannot also accept it for the owner. The answer always shows who gave it.

**Q12. Fill before phase 2.** The document puts all of Fill in phase 2. Will you let Fill units before then?
Recommendation: no. Fill starts with its portal in phase 2, and ADM-44 is dropped.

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

**Q16. Contract requests from tenants.** The screen list opens them to every employee, who may not see the contract.
Recommendation: only the company administrator.

## 4. Changes we would adjust

The client asked for any change that does not suit, with the reason. We would keep all of them, and adjust three:

| Change | Reason | Adjustment |
|---|---|---|
| A13, contracts on Google Drive | Anyone with access to the folder goes around the permissions, and downloads leave no record | Keep contracts in the platform. Decided |
| W15, several levels for a unit | One price range for the unit would not protect the more expensive levels | A price range for each level (Q21) |
| O10, someone else answers for the owner | An employee could approve an offer and also accept it for the owner | Not the person who prepared or approved it, and the owner is told (Q8) |

## 5. What the client asked for before the start

| Item | State |
|---|---|
| Table of roles, what each sees and does | Ready: [roles.md](roles.md). It changes with the answers to Q8 and Q11 |
| Changes that do not suit, with the reason | Ready: section 4 |
| Time and cost of each phase | To be calculated again with the 14 added pages, the new website design and several delivery levels for a unit |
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
| Delivery levels of each unit, with price per m² and handover time | Management | WEB-10, ADM-12 |
| Confirmation of the periods and limits, such as the reservation of 7 days | Business Square, before launch | ADM-80 |
| Tax rates, when each applies, whether prices include tax | Accountant and lawyer | ADM-33, ADM-39 |
| Commission rates, how they are calculated and when due | Management and Finance | ADM-40 |
| HubSpot access and field names, and whether its plan can move stages by rule | HubSpot administrator | SYS-08 |
| Zoho Books access | Finance | SYS-09 |
| WhatsApp provider, its cost, and the number of each branch | Business Square | WEB-16, ADM-21, ADM-70, SYS-10 |
| Google Sheets, BigQuery or a direct connection | Technical lead | SYS-12 |
| Consent for GA4 and Meta | Lawyer | WEB-23 |
| Personal data, consent wording, how long data is kept | Lawyer | WEB-24 |
| Number of locations, total area, client logos | Management | WEB-04 |
| Photographs, with one wide building photo for the homepage, addresses and facilities | Business Square | WEB-01, WEB-09, ADM-09 |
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

The client's message is the newest and wins, then the client's document, then the handoff, as the kit says.

| Point | Used in the stories |
|---|---|
| A Sales Employee registers a Fill client (UX design), or only the Leasing Manager may (access table) | The Leasing Manager, ADM-42 |
| Finance approves a settlement (discovery), or Management publishes it (R20) | Management publishes, ADM-50 |
| The kit's copy of the handoff and the newest page | The same, except icons for the two labels in R78 |
| The document names the owners with a management agreement for O4 to O8. The kit gives the same to owners with revenue sharing | Both, as in the kit. The document excludes only owners who lease to us |
| The document counts 200 m² in two steps of the filter | The kit's test: 200 m² belongs to "200 to 500" |
