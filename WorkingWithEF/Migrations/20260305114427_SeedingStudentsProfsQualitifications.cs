using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WorkingWithEF.Migrations
{
    /// <inheritdoc />
    public partial class SeedingStudentsProfsQualitifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Professors_ProfessorsId",
                table: "ProfessorQualification");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Qualifications_QualificationsId",
                table: "ProfessorQualification");

            migrationBuilder.RenameColumn(
                name: "QualificationsId",
                table: "ProfessorQualification",
                newName: "QualificationId");

            migrationBuilder.RenameColumn(
                name: "ProfessorsId",
                table: "ProfessorQualification",
                newName: "ProfessorId");

            migrationBuilder.RenameIndex(
                name: "IX_ProfessorQualification_QualificationsId",
                table: "ProfessorQualification",
                newName: "IX_ProfessorQualification_QualificationId");

            migrationBuilder.InsertData(
                table: "Professors",
                columns: new[] { "Id", "FirstName", "LastName", "Subject" },
                values: new object[,]
                {
                    { 1, "Nicholas", "Lennox", "Software Development" },
                    { 2, "Sarah", "Anderson", "Data Engineering" },
                    { 3, "David", "Nguyen", "Algorithms" },
                    { 4, "Maria", "Rodriguez", "Databases" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Dob", "FirstName", "LastName", "ProfessorId" },
                values: new object[,]
                {
                    { 1, new DateTime(2001, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Emma", "Hansen", null },
                    { 2, new DateTime(2000, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Liam", "Olsen", null },
                    { 3, new DateTime(2002, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sofia", "Berg", null },
                    { 4, new DateTime(2001, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Noah", "Johansen", null },
                    { 5, new DateTime(2003, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Olivia", "Larsen", null }
                });

            migrationBuilder.InsertData(
                table: "ProfessorQualification",
                columns: new[] { "ProfessorId", "QualificationId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 4 },
                    { 2, 2 },
                    { 2, 5 },
                    { 3, 2 },
                    { 4, 3 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorQualification_Professors_ProfessorId",
                table: "ProfessorQualification",
                column: "ProfessorId",
                principalTable: "Professors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfessorQualification_Qualifications_QualificationId",
                table: "ProfessorQualification",
                column: "QualificationId",
                principalTable: "Qualifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Professors_ProfessorId",
                table: "ProfessorQualification");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfessorQualification_Qualifications_QualificationId",
                table: "ProfessorQualification");

            migrationBuilder.DeleteData(
                table: "ProfessorQualification",
                keyColumns: new[] { "ProfessorId", "QualificationId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "ProfessorQualification",
                keyColumns: new[] { "ProfessorId", "QualificationId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "ProfessorQualification",
                keyColumns: new[] { "ProfessorId", "QualificationId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "ProfessorQualification",
                keyColumns: new[] { "ProfessorId", "QualificationId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "ProfessorQualification",
                keyColumns: new[] { "ProfessorId", "QualificationId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "ProfessorQualification",
                keyColumns: new[] { "ProfessorId", "QualificationId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Professors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Professors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Professors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Professors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.RenameColumn(
                name: "QualificationId",
                table: "ProfessorQualification",
                newName: "QualificationsId");

            migrationBuilder.RenameColumn(
                name: "ProfessorId",
                table: "ProfessorQualification",
                newName: "ProfessorsId");

            migrationBuilder.RenameIndex(
                name: "IX_ProfessorQualification_QualificationId",
                table: "ProfessorQualification",
                newName: "IX_ProfessorQualification_QualificationsId");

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
        }
    }
}
