using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OperatingModelLeavesProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // On what terms a property is run is a matter of its agreements, which can differ per part and change over time.
            migrationBuilder.DropColumn(
                name: "OperatingModel",
                schema: "property",
                table: "Properties");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OperatingModel",
                schema: "property",
                table: "Properties",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "CompanyOwned");
        }
    }
}
