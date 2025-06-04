using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Database.Migrations
{
    /// <inheritdoc />
    public partial class GVN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LessonGroups_Technics_TechnicId",
                table: "LessonGroups");

            migrationBuilder.DropIndex(
                name: "IX_LessonGroups_TechnicId",
                table: "LessonGroups");

            migrationBuilder.DropColumn(
                name: "TechnicId",
                table: "LessonGroups");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TechnicId",
                table: "LessonGroups",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LessonGroups_TechnicId",
                table: "LessonGroups",
                column: "TechnicId");

            migrationBuilder.AddForeignKey(
                name: "FK_LessonGroups_Technics_TechnicId",
                table: "LessonGroups",
                column: "TechnicId",
                principalTable: "Technics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
