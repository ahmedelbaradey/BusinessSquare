using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UnitStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_LeasedIsNotAvailable",
                schema: "inventory",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_OccupiedIsLeased",
                schema: "inventory",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_PublishedIsMarketable",
                schema: "inventory",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_UsableIsReady",
                schema: "inventory",
                table: "Units");

            migrationBuilder.AddColumn<string>(
                name: "BlockReason",
                schema: "inventory",
                table: "Units",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "BlockedUntil",
                schema: "inventory",
                table: "Units",
                type: "date",
                nullable: true);

            // The mapping that was agreed on 29 December 2026. Nobody knows why a unit was unavailable or until when, so it
            // becomes off the market instead of blocked. A unit without an image cannot stay on the website.
            migrationBuilder.Sql("""
                UPDATE inventory."Units" u SET
                    "PhysicalStatus" = CASE WHEN "PhysicalStatus" IN ('CoreAndShell', 'UnderFitOut') THEN 'AwaitingInspection' ELSE "PhysicalStatus" END,
                    "AvailabilityStatus" = CASE WHEN "AvailabilityStatus" = 'Unavailable' THEN 'OffMarket' ELSE 'Open' END,
                    "CommercialStatus" = CASE
                        WHEN "AvailabilityStatus" = 'Occupied' THEN 'Occupied'
                        WHEN "AvailabilityStatus" = 'Reserved' AND "CommercialStatus" = 'Leased' THEN 'Signed'
                        WHEN "AvailabilityStatus" = 'Reserved' THEN 'Reserved'
                        ELSE 'Vacant' END,
                    "PublicationStatus" = CASE WHEN "PublicationStatus" = 'Published'
                        AND EXISTS (SELECT 1 FROM inventory."UnitMedia" m WHERE m."UnitId" = u."Id" AND m."Kind" = 'Image' AND NOT m."IsDeleted") THEN 'Published' ELSE 'Hidden' END;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_BlockIsExplained",
                schema: "inventory",
                table: "Units",
                sql: "(\"AvailabilityStatus\" = 'Blocked') = (\"BlockReason\" IS NOT NULL) AND (\"BlockReason\" IS NULL) = (\"BlockedUntil\" IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_PublishedIsLettable",
                schema: "inventory",
                table: "Units",
                sql: "\"PublicationStatus\" <> 'Published' OR (\"PhysicalStatus\" = 'Ready' AND \"AvailabilityStatus\" = 'Open' AND \"CommercialStatus\" = 'Vacant')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_TakenIsOpen",
                schema: "inventory",
                table: "Units",
                sql: "\"CommercialStatus\" = 'Vacant' OR \"AvailabilityStatus\" = 'Open'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_BlockIsExplained",
                schema: "inventory",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_PublishedIsLettable",
                schema: "inventory",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_TakenIsOpen",
                schema: "inventory",
                table: "Units");

            // The old rules need a unit that is reserved or occupied to be ready.
            migrationBuilder.Sql("""
                UPDATE inventory."Units" SET
                    "PhysicalStatus" = CASE
                        WHEN "CommercialStatus" <> 'Vacant' THEN 'Ready'
                        WHEN "PhysicalStatus" = 'AwaitingInspection' THEN 'UnderFitOut'
                        ELSE "PhysicalStatus" END,
                    "AvailabilityStatus" = CASE
                        WHEN "CommercialStatus" = 'Occupied' THEN 'Occupied'
                        WHEN "CommercialStatus" IN ('Reserved', 'Signed') THEN 'Reserved'
                        WHEN "AvailabilityStatus" = 'Open' AND "PhysicalStatus" = 'Ready' THEN 'Available'
                        ELSE 'Unavailable' END,
                    "CommercialStatus" = CASE
                        WHEN "CommercialStatus" IN ('Signed', 'Occupied') THEN 'Leased'
                        WHEN "CommercialStatus" = 'Reserved' THEN 'UnderNegotiation'
                        WHEN "AvailabilityStatus" = 'Open' AND "PhysicalStatus" = 'Ready' THEN 'Offered'
                        ELSE 'NotOffered' END,
                    "PublicationStatus" = CASE WHEN "PublicationStatus" = 'Published' THEN 'Published' ELSE 'Unpublished' END;
                """);

            migrationBuilder.DropColumn(
                name: "BlockReason",
                schema: "inventory",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "BlockedUntil",
                schema: "inventory",
                table: "Units");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_LeasedIsNotAvailable",
                schema: "inventory",
                table: "Units",
                sql: "\"AvailabilityStatus\" <> 'Available' OR \"CommercialStatus\" <> 'Leased'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_OccupiedIsLeased",
                schema: "inventory",
                table: "Units",
                sql: "\"AvailabilityStatus\" <> 'Occupied' OR \"CommercialStatus\" = 'Leased'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_PublishedIsMarketable",
                schema: "inventory",
                table: "Units",
                sql: "\"PublicationStatus\" <> 'Published' OR (\"AvailabilityStatus\" = 'Available' AND \"CommercialStatus\" = 'Offered')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_UsableIsReady",
                schema: "inventory",
                table: "Units",
                sql: "\"AvailabilityStatus\" = 'Unavailable' OR \"PhysicalStatus\" = 'Ready'");
        }
    }
}
