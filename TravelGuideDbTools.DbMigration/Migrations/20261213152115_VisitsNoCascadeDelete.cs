using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelGuideDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class VisitsNoCascadeDelete : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Visits_Locations_LocationId",
            table: "Visits");

        migrationBuilder.DropForeignKey(
            name: "FK_Visits_Motorcycles_MotorcycleId",
            table: "Visits");

        migrationBuilder.AddForeignKey(
            name: "FK_Visits_Locations_LocationId",
            table: "Visits",
            column: "LocationId",
            principalTable: "Locations",
            principalColumn: "LocationId",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Visits_Motorcycles_MotorcycleId",
            table: "Visits",
            column: "MotorcycleId",
            principalTable: "Motorcycles",
            principalColumn: "MotorcycleId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Visits_Locations_LocationId",
            table: "Visits");

        migrationBuilder.DropForeignKey(
            name: "FK_Visits_Motorcycles_MotorcycleId",
            table: "Visits");

        migrationBuilder.AddForeignKey(
            name: "FK_Visits_Locations_LocationId",
            table: "Visits",
            column: "LocationId",
            principalTable: "Locations",
            principalColumn: "LocationId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Visits_Motorcycles_MotorcycleId",
            table: "Visits",
            column: "MotorcycleId",
            principalTable: "Motorcycles",
            principalColumn: "MotorcycleId",
            onDelete: ReferentialAction.Cascade);
    }
}
