using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DashboardConstructor.Migrations
{
    /// <inheritdoc />
    public partial class AddDashboardFeaturesAndDataSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccentColor",
                table: "Dashboards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "#2563eb");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Dashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SettingsJson",
                table: "Dashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Theme",
                table: "Dashboards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "light");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Dashboards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "default");

            migrationBuilder.CreateTable(
                name: "DataSources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DashboardId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SourceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataSources_Dashboards_DashboardId",
                        column: x => x.DashboardId,
                        principalTable: "Dashboards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataSources_DashboardId",
                table: "DataSources",
                column: "DashboardId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataSources");

            migrationBuilder.DropColumn(
                name: "AccentColor",
                table: "Dashboards");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Dashboards");

            migrationBuilder.DropColumn(
                name: "SettingsJson",
                table: "Dashboards");

            migrationBuilder.DropColumn(
                name: "Theme",
                table: "Dashboards");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Dashboards");
        }
    }
}
