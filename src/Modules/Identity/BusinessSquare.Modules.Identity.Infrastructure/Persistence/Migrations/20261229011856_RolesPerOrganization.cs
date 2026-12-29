using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RolesPerOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrganizationRoles",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "identity",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrganizationRoles_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRoles_OrganizationId",
                schema: "identity",
                table: "OrganizationRoles",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRoles_RoleId",
                schema: "identity",
                table: "OrganizationRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRoles_UserId_OrganizationId_RoleId",
                schema: "identity",
                table: "OrganizationRoles",
                columns: new[] { "UserId", "OrganizationId", "RoleId" },
                unique: true);

            // A role applied in every organization the person was a member of. Keep exactly that.
            migrationBuilder.Sql("""
                INSERT INTO identity."OrganizationRoles" ("Id", "UserId", "OrganizationId", "RoleId", "CreatedAt", "CreatedBy")
                SELECT gen_random_uuid(), m."UserId", m."OrganizationId", ur."RoleId", m."CreatedAt", m."CreatedBy"
                FROM identity."OrganizationMemberships" m
                JOIN identity."UserRoles" ur ON ur."UserId" = m."UserId"
                JOIN identity."Roles" r ON r."Id" = ur."RoleId"
                WHERE r."Name" NOT IN ('SuperAdmin', 'Owner', 'TenantAdministrator', 'TenantEmployee');

                DELETE FROM identity."UserRoles" ur USING identity."Roles" r
                WHERE r."Id" = ur."RoleId" AND r."Name" NOT IN ('SuperAdmin', 'Owner', 'TenantAdministrator', 'TenantEmployee');
                """);

            migrationBuilder.DropTable(
                name: "OrganizationMemberships",
                schema: "identity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrganizationMemberships",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationMemberships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationMemberships_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_OrganizationId",
                schema: "identity",
                table: "OrganizationMemberships",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_UserId_OrganizationId",
                schema: "identity",
                table: "OrganizationMemberships",
                columns: new[] { "UserId", "OrganizationId" },
                unique: true);

            // The old structure cannot hold different roles per organization, so somebody who had them gets all of them everywhere.
            migrationBuilder.Sql("""
                INSERT INTO identity."OrganizationMemberships" ("Id", "UserId", "OrganizationId", "CreatedAt")
                SELECT gen_random_uuid(), "UserId", "OrganizationId", min("CreatedAt") FROM identity."OrganizationRoles" GROUP BY "UserId", "OrganizationId";

                INSERT INTO identity."UserRoles" ("UserId", "RoleId")
                SELECT DISTINCT "UserId", "RoleId" FROM identity."OrganizationRoles" ON CONFLICT DO NOTHING;
                """);

            migrationBuilder.DropTable(
                name: "OrganizationRoles",
                schema: "identity");
        }
    }
}
