using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Quiz_platfrom.Migrations
{
    /// <inheritdoc />
    public partial class Seededrows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "OptionA", "OptionB", "OptionC", "OptionD", "Ques" },
                values: new object[,]
                {
                    { 1, "C", "Berlin", "Madrid", "Paris", "Rome", "What is the capital of France?" },
                    { 2, "B", "C++", "C#", "Java", "Python", "Which language is used in ASP.NET Core?" },
                    { 3, "B", "3", "4", "5", "22", "What is 2 + 2?" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
