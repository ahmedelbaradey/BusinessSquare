# 4. Identity and sessions

**Status:** accepted, December 2026

## Decision

The Identity module follows Learnexia's: ASP.NET Core Identity, short-lived JWT access tokens, rotating refresh tokens, user
sessions, a permission catalogue attached to roles, and a history of account changes.

- Access tokens last 15 minutes. Refresh tokens last 7 days, work once, and are stored only as hashes.
- Using an old refresh token again ends the session, because it means the token was copied. A 30-second grace period covers a
  browser that sent the same request twice.
- Every endpoint requires sign-in unless marked otherwise, and names the permission it needs.
- Sign-in and refresh are rate limited by address.

## Where we differ from Learnexia

Sessions live in PostgreSQL. Parent and child accounts, Google sign-in, captcha and fund-manager roles were left
out because Business Square has no use for them yet. There are no default passwords: the first administrator comes from
configuration, and without it nobody can sign in.

## Consequences

Removing a permission from a role takes effect when the access token is renewed, at most 15 minutes later.
There is no password reset by email yet.
