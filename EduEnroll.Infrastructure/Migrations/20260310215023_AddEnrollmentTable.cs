using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduEnroll.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrollmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnrolledCount",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "EnrolledCount", "StartDate" },
                values: new object[] { new DateTime(2026, 5, 10, 23, 50, 18, 279, DateTimeKind.Local).AddTicks(664), 0, new DateTime(2026, 3, 10, 23, 50, 18, 279, DateTimeKind.Local).AddTicks(559) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "EnrolledCount", "StartDate" },
                values: new object[] { new DateTime(2026, 6, 10, 23, 50, 18, 279, DateTimeKind.Local).AddTicks(689), 0, new DateTime(2026, 3, 10, 23, 50, 18, 279, DateTimeKind.Local).AddTicks(683) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnrolledCount",
                table: "Courses");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 5, 10, 14, 42, 12, 406, DateTimeKind.Local).AddTicks(6333), new DateTime(2026, 3, 10, 14, 42, 12, 406, DateTimeKind.Local).AddTicks(6227) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 6, 10, 14, 42, 12, 406, DateTimeKind.Local).AddTicks(6355), new DateTime(2026, 3, 10, 14, 42, 12, 406, DateTimeKind.Local).AddTicks(6349) });
        }
    }
}
