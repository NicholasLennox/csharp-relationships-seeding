using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkingWithEF.Migrations
{
    /// <inheritdoc />
    public partial class LetsSee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Professor_ProfessorsId",
                table: "ProfessorQualification");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Qualification_QualificationsId",
                table: "ProfessorQualification");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Professor_ProfessorId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Qualification",
                table: "Qualification");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Professor",
                table: "Professor");

            migrationBuilder.RenameTable(
                name: "Qualification",
                newName: "Qualifications");

            migrationBuilder.RenameTable(
                name: "Professor",
                newName: "Professors");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Qualifications",
                table: "Qualifications",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Professors",
                table: "Professors",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorQualification_Professors_ProfessorsId",
                table: "ProfessorQualification",
                column: "ProfessorsId",
                principalTable: "Professors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorQualification_Qualifications_QualificationsId",
                table: "ProfessorQualification",
                column: "QualificationsId",
                principalTable: "Qualifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Professors_ProfessorId",
                table: "Students",
                column: "ProfessorId",
                principalTable: "Professors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Professors_ProfessorsId",
                table: "ProfessorQualification");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Qualifications_QualificationsId",
                table: "ProfessorQualification");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Professors_ProfessorId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Qualifications",
                table: "Qualifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Professors",
                table: "Professors");

            migrationBuilder.RenameTable(
                name: "Qualifications",
                newName: "Qualification");

            migrationBuilder.RenameTable(
                name: "Professors",
                newName: "Professor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Qualification",
                table: "Qualification",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Professor",
                table: "Professor",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorQualification_Professor_ProfessorsId",
                table: "ProfessorQualification",
                column: "ProfessorsId",
                principalTable: "Professor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorQualification_Qualification_QualificationsId",
                table: "ProfessorQualification",
                column: "QualificationsId",
                principalTable: "Qualification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Professor_ProfessorId",
                table: "Students",
                column: "ProfessorId",
                principalTable: "Professor",
                principalColumn: "Id");
        }
    }
}
