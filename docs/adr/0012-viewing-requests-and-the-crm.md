# 12. Viewing requests and the CRM

**Status:** accepted, 29 December 2026

## Context

Visitors ask on the website to see a unit. HubSpot is where sales people work (R05), but there is no access to it yet, and an
outage must never lose a request (R06).

## Decision

The **Leasing** module saves a request first and answers the visitor with a reference. A background job then sends it to the CRM.

- `Lead` is what the visitor sent. `LeadDelivery` is how far it has got: waiting, needs a contact choice, or delivered.
- The website sends a `submissionId` with each form. Sending the same form again returns the same reference.
- One server at a time runs the job, and one lock per request keeps the job and a person assigning it apart. Failed tries are
  repeated after `Crm:RetryAfterSeconds`; the last value repeats until it succeeds.
- **One person, one contact (R07):** found by phone number, then by email. A known contact is completed, never overwritten. When
  the phone number and the email belong to two contacts, a person chooses.
- **One deal per person and unit:** a repeated request joins the open deal for the same unit. Another unit, or a closed deal,
  starts a new one. The source is written when the deal is created and stays.
- **The CRM decides who the employee is (R37):** an assignment is a proposal until the CRM has confirmed it, and only then does
  the employee see the request. All requests of a deal have the same employee.

`Crm:Provider` says what is connected:

| Value | Meaning |
|---|---|
| `None` (default) | Requests are kept and wait with the problem `NotConnected` |
| `StandIn` | A stand-in for HubSpot in this database, schema `crm_stand_in`. For development and tests; the API does not start with it in Production |

A HubSpot adapter implements `ICrmContacts` and `ICrmDeals`. Requests that waited are then sent.

## Who sees what

- Anyone: published units of active properties, without operator, owner, statuses or original file names.
- `Leads.View` and `Leads.Manage`: requests for units of the organizations a person works in.
- `Leads.ViewOwn` (Sales): only requests assigned to them.

## Consequences

- A request holds personal data, and so does its audit log. How long to keep it is an open value of the kit.
- The visitor limit counts per address. The website's server has to pass the visitor's address on and be listed in
  `TrustedProxies`, or all visitors share one limit.
