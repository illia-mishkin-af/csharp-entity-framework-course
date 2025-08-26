using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EntityFrameworkProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatabaseWithNewEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Jane Smith" },
                    { 3, "Emily Johnson" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "AuthorId", "DatePublished", "Description", "FullPrice", "Level", "Name" },
                values: new object[,]
                {
                    { 3, 2, new DateTime(2023, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Description for C# Advanced", 149f, 2, "C# Advanced" },
                    { 4, 3, new DateTime(2023, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Description for EF Core Basics", 59f, 0, "EF Core Basics" },
                    { 5, 2, new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Description for ASP.NET Core Basics", 79f, 0, "ASP.NET Core Basics" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
