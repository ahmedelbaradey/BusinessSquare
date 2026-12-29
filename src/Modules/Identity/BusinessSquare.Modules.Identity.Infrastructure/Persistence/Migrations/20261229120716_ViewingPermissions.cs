using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ViewingPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // From the access table in spec/permissions.json, "Viewings". Roles somebody made get nothing by themselves.
            migrationBuilder.Sql("""
                INSERT INTO identity."RoleClaims" ("RoleId", "ClaimType", "ClaimValue")
                SELECT r."Id", 'permission', p."Code" FROM identity."Roles" r JOIN (VALUES
                    ('SuperAdmin', 'Viewings.View'), ('Management', 'Viewings.View'),
                    ('BranchManager', 'Viewings.View'), ('LeasingManager', 'Viewings.View'), ('CustomerService', 'Viewings.View'),
                    ('BranchManager', 'Viewings.Manage'), ('LeasingManager', 'Viewings.Manage'), ('CustomerService', 'Viewings.Manage'),
                    ('Sales', 'Viewings.ManageOwn')) p ("Role", "Code") ON p."Role" = r."Name"
                WHERE r."IsSystem";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""DELETE FROM identity."RoleClaims" WHERE "ClaimType" = 'permission' AND "ClaimValue" IN ('Viewings.View', 'Viewings.Manage', 'Viewings.ManageOwn');""");
        }
    }
}
