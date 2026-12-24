using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoCrudApi.Migrations;

/// <inheritdoc />
public partial class _20261224092909_UpdateLocationAndModelBuilder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Location",
            table: "Listings");

        migrationBuilder.AddColumn<int>(
            name: "LocationId",
            table: "Listings",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "Locations",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                LocationName = table.Column<string>(type: "TEXT", nullable: false),
                Slug = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Locations", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Locations",
            columns: new[] { "Id", "LocationName", "Slug" },
            values: new object[,]
            {
                { 1, "Toronto, ON", "Toronto, ON" },
                { 2, "Scarbrough, ON", "Scarbrough, ON" },
                { 3, "Montreal, QC", "Montreal, QC" },
                { 4, "Shanghai, CN", "Shanghai, CN" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Listings_LocationId",
            table: "Listings",
            column: "LocationId");

        migrationBuilder.AddForeignKey(
            name: "FK_Listings_Locations_LocationId",
            table: "Listings",
            column: "LocationId",
            principalTable: "Locations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Listings_Locations_LocationId",
            table: "Listings");

        migrationBuilder.DropTable(
            name: "Locations");

        migrationBuilder.DropIndex(
            name: "IX_Listings_LocationId",
            table: "Listings");

        migrationBuilder.DropColumn(
            name: "LocationId",
            table: "Listings");

        migrationBuilder.AddColumn<string>(
            name: "Location",
            table: "Listings",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }
}
