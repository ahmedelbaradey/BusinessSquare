# 13. Public website

**Status:** accepted, 29 December 2026

## Decision

- The website is a Next.js app of its own (`frontend/apps/public-website`). Its server renders the pages, so search engines and
  slow phones get finished text. Arabic is at `/ar`, English at `/en`.
- It reads the API's `public` endpoints only and has no session. Page scripts reach them through the website's own address.
- Pages are not cached: a unit leaves the website the moment it is taken (R01). Its page then offers similar units, with the
  same answer as for a unit that never existed. Resized photos can stay in the server's image cache for some hours.
- Filters live in the page address (R54). The API decides which spaces are large and puts them in order.
- The form is sent without leaving the page. A lost connection or a mistake keeps everything that was typed, and sending the same
  answers again is one request ([ADR 12](0012-viewing-requests-and-the-crm.md)).
- The homepage has the look of the client's document (W12 to W18). It is set in `site.css` and applies to the website alone. Its search
  works without scripts. Behind it stands the photo of a published space until there is one of a building, and never a sample.
- A first visit to `/` opens in the first language of the browser when that is Arabic or English, and otherwise in Arabic.
- The UTM values of the first visit stay in the browser tab and travel with the request (R48).

## Not there yet

- The services, property owners, about and general contact pages of the kit. The red band for property owners comes with their page.
- Prices: every unit says "Price on request" until there are price ranges (R02, R33).
- Maps, WhatsApp (R36), and events for GA4 and Meta, which wait for the lawyer's consent text.
