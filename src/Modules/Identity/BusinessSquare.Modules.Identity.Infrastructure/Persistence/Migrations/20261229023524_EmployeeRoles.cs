using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The names and the access that were agreed on 29 December 2026. Changes people made to these roles are replaced.
            // The seeder adds the new roles, and keeps the super admin's permissions up to date by itself.
            migrationBuilder.Sql("""
                UPDATE identity."Roles" SET "Name" = 'LeasingManager', "NormalizedName" = 'LEASINGMANAGER' WHERE "Name" = 'LeasingEmployee';
                UPDATE identity."Roles" SET "Name" = 'OperationsManager', "NormalizedName" = 'OPERATIONSMANAGER' WHERE "Name" = 'Operations';

                CREATE TEMP TABLE agreed_access ("Role" text, "Codes" text);
                INSERT INTO agreed_access VALUES
                    ('Management', 'Dashboard.View Organizations.View Organizations.Manage Properties.View Units.View Owners.View Agreements.View Agreements.Approve Tenants.View PortalUsers.View Users.View'),
                    ('BranchManager', 'Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit Units.Publish Owners.View Tenants.View PortalUsers.View PortalUsers.Manage'),
                    ('LeasingManager', 'Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit Units.Publish Owners.View Owners.Manage Tenants.View Tenants.Manage'),
                    ('OperationsManager', 'Dashboard.View Organizations.View Properties.View Properties.Edit Units.View Units.Edit Owners.View Tenants.View'),
                    ('Finance', 'Dashboard.View Organizations.View Owners.View Owners.Manage Agreements.View Agreements.Manage Tenants.View Tenants.Manage');

                DELETE FROM identity."RoleClaims" c USING identity."Roles" r, agreed_access a
                WHERE c."RoleId" = r."Id" AND r."Name" = a."Role" AND r."IsSystem" AND c."ClaimType" = 'permission';

                INSERT INTO identity."RoleClaims" ("RoleId", "ClaimType", "ClaimValue")
                SELECT r."Id", 'permission', unnest(string_to_array(a."Codes", ' ')) FROM agreed_access a JOIN identity."Roles" r ON r."Name" = a."Role" AND r."IsSystem";

                DROP TABLE agreed_access;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The names only. What each role may do can be set in the dashboard.
            migrationBuilder.Sql("""
                UPDATE identity."Roles" SET "Name" = 'LeasingEmployee', "NormalizedName" = 'LEASINGEMPLOYEE' WHERE "Name" = 'LeasingManager';
                UPDATE identity."Roles" SET "Name" = 'Operations', "NormalizedName" = 'OPERATIONS' WHERE "Name" = 'OperationsManager';
                """);
        }
    }
}
