using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AirWatch.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TrackedCities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AddedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackedCities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AqiSnapshots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TrackedCityId = table.Column<int>(type: "INTEGER", nullable: false),
                    AqiUs = table.Column<int>(type: "INTEGER", nullable: false),
                    MainPollutant = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Temperature = table.Column<double>(type: "REAL", nullable: false),
                    Humidity = table.Column<int>(type: "INTEGER", nullable: false),
                    WindSpeed = table.Column<double>(type: "REAL", nullable: false),
                    WeatherIcon = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    FetchedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AqiSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AqiSnapshots_TrackedCities_TrackedCityId",
                        column: x => x.TrackedCityId,
                        principalTable: "TrackedCities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AqiSnapshots_FetchedAt",
                table: "AqiSnapshots",
                column: "FetchedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AqiSnapshots_TrackedCityId",
                table: "AqiSnapshots",
                column: "TrackedCityId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackedCities_City_State_Country",
                table: "TrackedCities",
                columns: new[] { "City", "State", "Country" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AqiSnapshots");

            migrationBuilder.DropTable(
                name: "TrackedCities");
        }
    }
}
