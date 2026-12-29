using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UnitStatusPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Changing a unit's statuses was part of Units.Edit. Built-in roles get what the kit says; a role somebody made
            // keeps being able to do everything it could.
            migrationBuilder.Sql("""
                INSERT INTO identity."RoleClaims" ("RoleId", "ClaimType", "ClaimValue")
                SELECT r."Id", 'permission', p."Code" FROM identity."Roles" r CROSS JOIN (VALUES ('Units.ChangeCondition'), ('Units.ChangeAvailability')) p ("Code")
                WHERE CASE WHEN r."IsSystem"
                    THEN r."Name" = 'SuperAdmin' OR (r."Name", p."Code") IN (('OperationsManager', 'Units.ChangeCondition'), ('BranchManager', 'Units.ChangeAvailability'), ('LeasingManager', 'Units.ChangeAvailability'))
                    ELSE EXISTS (SELECT 1 FROM identity."RoleClaims" c WHERE c."RoleId" = r."Id" AND c."ClaimType" = 'permission' AND c."ClaimValue" = 'Units.Edit') END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""DELETE FROM identity."RoleClaims" WHERE "ClaimType" = 'permission' AND "ClaimValue" IN ('Units.ChangeCondition', 'Units.ChangeAvailability');""");
        }
    }
}
