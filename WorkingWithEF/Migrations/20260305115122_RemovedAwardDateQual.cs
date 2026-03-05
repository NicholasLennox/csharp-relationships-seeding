using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkingWithEF.Migrations
{
    /// <inheritdoc />
    public partial class RemovedAwardDateQual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AwardDate",
                table: "Qualifications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AwardDate",
                table: "Qualifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "AwardDate",
                value: new DateTime(2018, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "AwardDate",
                value: new DateTime(2020, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "AwardDate",
                value: new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 4,
                column: "AwardDate",
                value: new DateTime(2017, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Qualifications",
                keyColumn: "Id",
                keyValue: 5,
                column: "AwardDate",
                value: new DateTime(2022, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
