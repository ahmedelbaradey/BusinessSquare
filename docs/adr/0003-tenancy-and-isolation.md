# 3. Tenancy and data isolation

**Status:** accepted, December 2026

## Terms

- **Organization**: a Business Square operating company or one of its branches. Staff belong to organizations.
- **Tenant**: a company that rents space. It is a customer, not a separate installation.
  Confirmed by the project owner on 28 December 2026.
- **Owner**: a person or company that owns property.

## Decision

All data shares one database. Two boundaries apply:

- staff reach the records of the organizations where they hold a role that allows the request;
- tenant users see only their own tenant.

Who may see what is read from the database on every request, using the signed-in user's id. An organization or tenant id sent
by a client is only ever a filter within that, never a source of access.

EF Core query filters apply the boundary to every query, so a forgotten `Where` cannot leak data. A request with no resolved
scope sees nothing. A record outside the scope answers 404, the same as one that does not exist.

### Roles are held in a place

Decided by the project owner on 29 December 2026:

- someone can work in several branches and hold one or more roles in each;
- a role held in a company covers all its branches, and roles held in a branch add to it;
- super admin and the portal roles (owner, tenant administrator, tenant employee) belong to no organization.

Having a permission somewhere is therefore not enough. For each request, `OrganizationScopeResolver` reads the permission the
endpoint names and finds the organizations where one of the user's roles includes it. Only those reach the query filters. A
manager of Cairo who holds Finance in Giza can open a Giza property, but changing it answers 404. An endpoint that names no
permission reaches no organization's records.

The access token lists what the user may do somewhere, which decides between 403 and 404 and which menu items appear. It never
decides where. Changing somebody's roles signs them out.

Super admins see everything, and only they manage users and roles.

Staff who manage a tenant add its members by email, because only super admins can list users. Access to the tenant is checked
before the email is looked up, so nobody else can use this to find out who has an account.

## Consequences

- Moving one large customer to its own database stays possible, since access goes through one scope object.
- A request that needs two permissions reaches only the organizations where the user has both.
- Owner and tenant roles hold no staff permissions. The portals will have their own endpoints.
