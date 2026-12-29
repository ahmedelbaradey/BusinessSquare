using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgreementCoverage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Coverage",
                schema: "ownership",
                table: "Agreements",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "PlaceId",
                schema: "ownership",
                table: "Agreements",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Until now every agreement was for a whole property, and its type repeated how the property was operated.
            migrationBuilder.Sql("""
                UPDATE ownership."Agreements" SET
                    "Coverage" = 'Property', "PlaceId" = "PropertyId",
                    "Type" = CASE "Type" WHEN 'ThirdPartyManagement' THEN 'Management' WHEN 'MasterLease' THEN 'Lease' ELSE 'RevenueSharing' END;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Agreements_PlaceId",
                schema: "ownership",
                table: "Agreements",
                column: "PlaceId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Agreements_WholeIsTheProperty",
                schema: "ownership",
                table: "Agreements",
                sql: "(\"Coverage\" = 'Property') = (\"PlaceId\" = \"PropertyId\")");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Which part was covered is lost, and Fill, which did not exist, becomes the closest type there was.
            migrationBuilder.Sql("""
                UPDATE ownership."Agreements" SET
                    "Type" = CASE "Type" WHEN 'Lease' THEN 'MasterLease' WHEN 'RevenueSharing' THEN 'RevenueShare' ELSE 'ThirdPartyManagement' END;
                """);

            migrationBuilder.DropIndex(
                name: "IX_Agreements_PlaceId",
                schema: "ownership",
                table: "Agreements");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Agreements_WholeIsTheProperty",
                schema: "ownership",
                table: "Agreements");

            migrationBuilder.DropColumn(
                name: "Coverage",
                schema: "ownership",
                table: "Agreements");

            migrationBuilder.DropColumn(
                name: "PlaceId",
                schema: "ownership",
                table: "Agreements");
        }
    }
}
