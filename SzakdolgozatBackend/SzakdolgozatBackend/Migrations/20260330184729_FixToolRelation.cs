using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SzakdolgozatBackend.Migrations
{
    /// <inheritdoc />
    public partial class FixToolRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Tools_ToolId",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_ToolId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ToolId",
                table: "Projects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ToolId",
                table: "Projects",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ToolId",
                table: "Projects",
                column: "ToolId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Tools_ToolId",
                table: "Projects",
                column: "ToolId",
                principalTable: "Tools",
                principalColumn: "Id");
        }
    }
}
