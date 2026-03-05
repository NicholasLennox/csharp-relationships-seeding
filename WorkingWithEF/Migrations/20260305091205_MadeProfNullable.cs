using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkingWithEF.Migrations
{
    /// <inheritdoc />
    public partial class MadeProfNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Professor_ProfessorId",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "ProfessorId",
                table: "Students",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Professor_ProfessorId",
                table: "Students",
                column: "ProfessorId",
                principalTable: "Professor",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Professor_ProfessorId",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "ProfessorId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Professor_ProfessorId",
                table: "Students",
                column: "ProfessorId",
                principalTable: "Professor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
