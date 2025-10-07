using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Quiz_platfrom.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsersStatic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "DisplayName", "Email", "PasswordHash" },
                values: new object[,]
                {
                    { 1, "Admin", "admin@quiz.com", "AQAAAAIAAYagAAAAEGGfEMqRye5J5JQvQ0i3cYxkbhZ6Z5xWgN9boI+0g==" },
                    { 2, "Demo User", "demo@quiz.com", "AQAAAAIAAYagAAAAEH2N+ReFm6Jv9hhlKmAgG3QJWcoNn6jEBCc8uLZhg==" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
