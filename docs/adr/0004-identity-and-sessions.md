# 4. Identity and sessions

**Status:** accepted, December 2026

## Decision

The Identity module follows Learnexia's: ASP.NET Core Identity, short-lived JWT access tokens, rotating refresh tokens, user
sessions, a permission catalogue attached to roles, and a history of account changes.

- Access tokens last 15 minutes. Refresh tokens last 7 days, work once, and are stored only as hashes.
- Using an old refresh token again ends the session, because it means the token was copied. A 30-second grace period covers a
  browser that sent the same request twice.
- Every endpoint requires sign-in unless marked otherwise, and names the permission it needs.
- Sign-in is rate limited by address. Refresh is not: its tokens are 256 random bits, so guessing is hopeless, and a whole
  office may share one address.
- Changing a user's roles ends their sessions. Otherwise a demoted super admin could use the old token to restore their rights.
- There is always at least one active super admin; removing or suspending the last one is refused.

## Where we differ from Learnexia

Sessions live in PostgreSQL. Parent and child accounts, Google sign-in, captcha and fund-manager roles were left
out because Business Square has no use for them yet. There are no default passwords: the first administrator comes from
configuration, and without it nobody can sign in.

## Consequences

Changing the permissions of a role takes effect when the access token is renewed, at most 15 minutes later.
There is no password reset by email yet.
