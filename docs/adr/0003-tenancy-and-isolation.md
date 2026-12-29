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

### What each role may do

The access table of the kit (`spec/permissions.json`) decides, approved on 29 December 2026. "Manage" includes adding and
deleting, "Edit" does not, and "Approve" includes viewing. `IdentitySeeder` holds the result, and `RolePermissionMatrixTests`
states it a second time, so a change has to be made on purpose.

- Super admins reach every organization, but only with the permissions in `Permissions.OfSuperAdmin`. They look at owners,
  tenants and agreements and change none of them. One who also holds Finance in a company has Finance's permissions there only.
- Only super admins add or delete properties and units, and only they change users and roles. Management sees the people and roles of its
  own companies.
- Finance drafts owner agreements and records who owns what. Management approves and ends agreements. Finance opens no
  properties or units.
- The Operations Manager says what condition a unit is in. The Branch and Leasing Managers open, block or withdraw it and, until
  offers and contracts do so, record who has it.
- Who may use the Tenant Portal is separate from the tenant's record, with a permission of its own.
- Sales will work with their own leads, viewings, offers and commissions. Until those exist they see their branch and nothing else.

Staff who manage a tenant add its members by email, because only super admins can list users. Access to the tenant is checked
before the email is looked up, so nobody else can use this to find out who has an account.

## Consequences

- Moving one large customer to its own database stays possible, since access goes through one scope object.
- A request that needs two permissions reaches only the organizations where the user has both.
- Owner and tenant roles hold no staff permissions. The portals will have their own endpoints.
