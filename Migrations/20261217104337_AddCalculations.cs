using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeatExchangeWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddCalculations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calculations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: true),
                    LayerHeight = table.Column<double>(type: "REAL", nullable: false),
                    ParticleDiameter = table.Column<double>(type: "REAL", nullable: false),
                    MaterialInitialTemperature = table.Column<double>(type: "REAL", nullable: false),
                    GasInitialTemperature = table.Column<double>(type: "REAL", nullable: false),
                    GasVelocity = table.Column<double>(type: "REAL", nullable: false),
                    GasHeatCapacity = table.Column<double>(type: "REAL", nullable: false),
                    MaterialMassFlow = table.Column<double>(type: "REAL", nullable: false),
                    MaterialHeatCapacity = table.Column<double>(type: "REAL", nullable: false),
                    VolumetricHeatTransferCoefficient = table.Column<double>(type: "REAL", nullable: false),
                    ApparatusDiameter = table.Column<double>(type: "REAL", nullable: false),
                    ResultsJson = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calculations", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calculations");
        }
    }
}
