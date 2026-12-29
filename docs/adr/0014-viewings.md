# 14. Viewings

**Status:** accepted, 29 December 2026

## Context

Somebody has to agree on a time with a visitor, receive them, and say what came of it (R13). The Branch Manager receives the
client (R37) but does not see requests, and a Sales Employee sees only their own work (R65).

## Decision

- A `Viewing` belongs to one request and is about the unit of that request. Another unit is another request, because it has a
  deal of its own. The kit's status "requested" is a request without a viewing, so a viewing starts as **Confirmed** and ends as
  **Cancelled** or **Done**. What has ended does not change.
- A request has one planned viewing at a time. The one before has to be cancelled or done first.
- An outcome is one of *interested*, *not suitable* and *did not attend*, and can be recorded once the viewing has begun.
- The time is one that people in Egypt read and type. The API takes and returns moments with an offset, and the calendar is asked
  for by days in Egypt.
- When a request goes to another employee, a planned viewing the first one was going to do goes with it.

## Who may do what

| Permission | Roles | Meaning |
|---|---|---|
| `Viewings.View` | Super Admin, Management, and the three below | Every viewing where they work |
| `Viewings.Manage` | Leasing Manager, Branch Manager, Customer Service | Move, cancel, record the outcome. Planning also needs `Leads.View` |
| `Viewings.ManageOwn` | Sales | The same for viewings they do and those of their own requests |

## Telling the CRM

A change marks the delivery of its request, and the background job of [decision 12](0012-viewing-requests-and-the-crm.md) sends
how all viewings of the request stand. An outage therefore delays the report and nothing else. The adapter moves an early deal
to the stage "Visit" when a viewing is confirmed.

## Consequences

- Nothing is sent to the visitor yet, and the pages say so. That needs WhatsApp or email.
- Two viewings of one employee at the same time are not refused: how long a viewing takes is not decided.
