using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EduEnroll.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "EndDate", "MaxCapacity", "StartDate", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Clean Architecture 101" },
                    { 2, new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mastering Dapper" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Email", "Name", "PasswordHash" },
                values: new object[] { 1, "ahmed@test.com", "Ahmed Mohamed", "123456" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
