using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WorkingWithEF.Migrations
{
    /// <inheritdoc />
    public partial class SeedingQual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Qualifications",
                columns: new[] { "Id", "AwardDate", "Category", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2018, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Degree", "Bachelor's Degree" },
                    { 2, new DateTime(2020, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Degree", "Master's Degree" },
                    { 3, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Degree", "PhD" },
                    { 4, new DateTime(2017, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Diploma", "Diploma in Software Development" },
                    { 5, new DateTime(2022, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Certificate", "Certificate in Data Engineering" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
