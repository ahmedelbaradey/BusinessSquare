# User stories for all platforms

Written on 29 December 2026 and changed on 30 December 2026, before more building starts. They cover all 85 screens, 78 rules and 51 acceptance tests of the [kit](../business-square-claude-code-kit/business-square-platform/CLAUDE.md), and all 50 changes in the [client's document](client-changes.md).

**To read or send them, open [index.html](index.html) in a browser.** It holds the stories, the client's changes, the added pages with drawings, the screens, rules and tests, the questions and the roles in one file.

**Not final yet.** The pictures of the new website design are missing, and 12 questions are open. Both are in [changes-and-questions.md](changes-and-questions.md).

| Platform | Stories | Phase 1 | Phase 2 | Phase 3 | Built | Partly built | Started | Not built |
|---|---|---|---|---|---|---|---|---|
| [Website](1-website.md) | 25 | 25 | 0 | 0 | 7 | 8 | 0 | 10 |
| [Admin](2-admin.md) | 80 | 49 | 28 | 3 | 7 | 14 | 0 | 59 |
| [Owner Portal](3-owner-portal.md) | 29 | 0 | 29 | 0 | 0 | 0 | 0 | 29 |
| [Tenant Portal](4-tenant-portal.md) | 20 | 0 | 18 | 2 | 0 | 0 | 0 | 20 |
| [Shared](5-shared.md) | 17 | 14 | 3 | 0 | 1 | 6 | 0 | 10 |
| **Total** | 171 | 88 | 78 | 5 | 15 | 28 | 0 | 128 |

- [6-added-pages.md](6-added-pages.md): 14 pages that the kit does not draw but the stories need.
- [roles.md](roles.md): what each role sees and does.
- [client-changes.md](client-changes.md): the client's document, as received.
- [changes-and-questions.md](changes-and-questions.md): what the client changes, contradictions between the documents, questions with a recommendation, and values that only Business Square can give.

## How to read a story

- **WEB, ADM, OWN, TEN, SYS** are our numbers. **W, O, A, T** with a number are the client's changes.
- **Screen** is the screen's id in the kit or in [6-added-pages.md](6-added-pages.md). "none" means that the kit has no screen for the story and that no drawing is needed.
- **Rules** are the kit's rules, R01 to R78. **Kit test** names an acceptance test of the kit that must pass.
- **Waits for** names a question or a value. The story can be prepared, but not finished, before the answer.

| Status | Meaning |
|---|---|
| Built | On the main branch, and tested |
| Partly built | Some of it is on the main branch. "Missing" says what is not |
| Started | Being written, not finished or tested |
| Not built | No code yet |

## What every story must also meet

These are not repeated in each story. A story is done when they hold too.

- It works in Arabic and English, from 360 pixels wide, with a keyboard and a screen reader (WCAG 2.2 AA).
- The server checks the permission on every request. What is not allowed answers "not found", and a field that is not allowed is left out.
- Every mistake that can be expected has a clear message in both languages. Nothing the person typed is lost.
- A page shows that it is loading, says why it is empty, and offers "try again" when something fails.
- Approving, publishing, cancelling and removing ask first, and name the item and the effect.
- A second tap changes nothing. When two people edit at once, the older version is refused.
- Every change is recorded: who, when, the old and the new value.
- Values from HubSpot and Zoho Books are read only, and show their source and age.
- Limits, periods and rates are settings, not part of the code.
- It has automatic tests, including one for a person without the permission.
- No name, price or photo from the prototype goes live.

## After a change

The text files are the source. After changing one, run this from the root of the repository. It checks that every screen, rule, test and client's change still has a story, and writes the counts above and index.html again.

```
python -X utf8 docs/user-stories/html/build.py
```

## Not included

As agreed in the kit, these are separate decisions for later: online payment, booking by people who are not tenants, viewings in Google Calendar, an AI assistant on WhatsApp, and native phone apps.
