using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpaceWebApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rockets_EngineTypes_engineTypeId",
                table: "Rockets");

            migrationBuilder.RenameColumn(
                name: "productionDate",
                table: "Rockets",
                newName: "ProductionDate");

            migrationBuilder.RenameColumn(
                name: "engineTypeId",
                table: "Rockets",
                newName: "EngineTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Rockets_engineTypeId",
                table: "Rockets",
                newName: "IX_Rockets_EngineTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rockets_EngineTypes_EngineTypeId",
                table: "Rockets",
                column: "EngineTypeId",
                principalTable: "EngineTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rockets_EngineTypes_EngineTypeId",
                table: "Rockets");

            migrationBuilder.RenameColumn(
                name: "ProductionDate",
                table: "Rockets",
                newName: "productionDate");

            migrationBuilder.RenameColumn(
                name: "EngineTypeId",
                table: "Rockets",
                newName: "engineTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Rockets_EngineTypeId",
                table: "Rockets",
                newName: "IX_Rockets_engineTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rockets_EngineTypes_engineTypeId",
                table: "Rockets",
                column: "engineTypeId",
                principalTable: "EngineTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
