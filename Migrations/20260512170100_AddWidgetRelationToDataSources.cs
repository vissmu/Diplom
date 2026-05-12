using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DashboardConstructor.Migrations
{
    /// <inheritdoc />
    public partial class AddWidgetRelationToDataSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WidgetId",
                table: "DataSources",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataSources_WidgetId",
                table: "DataSources",
                column: "WidgetId");

            migrationBuilder.AddForeignKey(
                name: "FK_DataSources_Widgets_WidgetId",
                table: "DataSources",
                column: "WidgetId",
                principalTable: "Widgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataSources_Widgets_WidgetId",
                table: "DataSources");

            migrationBuilder.DropIndex(
                name: "IX_DataSources_WidgetId",
                table: "DataSources");

            migrationBuilder.DropColumn(
                name: "WidgetId",
                table: "DataSources");
        }
    }
}
