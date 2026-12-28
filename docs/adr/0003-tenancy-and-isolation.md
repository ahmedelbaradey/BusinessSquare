# 3. Tenancy and data isolation

**Status:** accepted, December 2026

## Terms

- **Organization**: a Business Square operating company or one of its branches. Staff belong to organizations.
- **Tenant**: a company that rents space. It is a customer, not a separate installation.
  Confirmed by the project owner on 28 December 2026.
- **Owner**: a person or company that owns property.

## Decision

All data shares one database. Two boundaries apply:

- staff see the records of the organizations they are members of;
- tenant users see only their own tenant.

Who may see what is read from the database on every request, using the signed-in user's id. An organization or tenant id sent
by a client is only ever a filter within that, never a source of access.

EF Core query filters apply the boundary to every query, so a forgotten `Where` cannot leak data. A request with no resolved
scope sees nothing. A record outside the scope answers 404, the same as one that does not exist.

Super admins see everything, and only they manage users and roles.

Staff who manage a tenant add its members by email, because only super admins can list users. Access to the tenant is checked
before the email is looked up, so nobody else can use this to find out who has an account.

## Consequences

- Moving one large customer to its own database stays possible, since access goes through one scope object.
- Roles apply to the user everywhere. Membership says where they work, not what they may do there, so someone cannot yet be a
  manager in one branch and a leasing employee in another.
- Owner and tenant roles hold no staff permissions. The portals will have their own endpoints.
