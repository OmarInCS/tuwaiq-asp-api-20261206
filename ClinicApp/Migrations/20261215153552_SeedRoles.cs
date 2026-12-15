using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "9b976cc8-48ec-4c54-bcc0-f2c6dd6714ba", "9b976cc8-48ec-4c54-bcc0-f2c6dd6714ba", "APP_ADMIN", "APP_ADMIN" },
                    { "a49542f0-4bb8-4924-9930-d7e5562e480d", "a49542f0-4bb8-4924-9930-d7e5562e480d", "DOCTOR", "DOCTOR" },
                    { "c11924d4-7f52-4a8b-9bd3-5c64df387e6c", "c11924d4-7f52-4a8b-9bd3-5c64df387e6c", "FRONT_OFFICE", "FRONT_OFFICE" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9b976cc8-48ec-4c54-bcc0-f2c6dd6714ba");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a49542f0-4bb8-4924-9930-d7e5562e480d");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c11924d4-7f52-4a8b-9bd3-5c64df387e6c");
        }
    }
}
