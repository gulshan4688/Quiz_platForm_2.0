using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Quiz_platfrom.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Topic",
                table: "Questions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Topic",
                value: "world");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Topic",
                value: "programming ");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Topic",
                value: "maths");

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "OptionA", "OptionB", "OptionC", "OptionD", "Ques", "Topic" },
                values: new object[,]
                {
                    { 4, "A", "color", "background-color", "font-color", "text-color", "Which property is used to change text color in CSS?", "css" },
                    { 5, "A", "#", ".", "@", "$", "Which symbol is used for ID selector in CSS?", "css" },
                    { 6, "B", "Creative Style System", "Cascading Style Sheets", "Colorful Style Syntax", "Computer Style Sheets", "What does CSS stand for?", "css" },
                    { 7, "A", "Responsive Design", "Back-end Development", "Database Management", "Networking", "Bootstrap is mainly used for?", "bootstrap" },
                    { 8, "A", "fw-bold", "text-bold", "bold-text", "strong", "Which Bootstrap class makes text bold?", "bootstrap" },
                    { 9, "A", "12-column grid", "10-column grid", "8-column grid", "6-column grid", "Bootstrap uses which grid system?", "bootstrap" },
                    { 10, "B", "Server-side scripting", "Simplifying JavaScript and DOM manipulation", "Database queries", "Styling pages", "What is jQuery primarily used for?", "jquery" },
                    { 11, "A", "$", "#", "&", "%", "Which symbol is used in jQuery?", "jquery" },
                    { 12, "A", "$(document).ready()", "window.onload()", "document.onload()", "ready(document)", "Which function is used to run code after DOM is ready?", "jquery" },
                    { 13, "A", "int", "number", "float64", "decimal", "Which of these is a valid C++ data type?", "cpp" },
                    { 14, "A", ".", "->", "::", "#", "Which operator is used to access class members in C++?", "cpp" },
                    { 15, "A", "class", "struct", "define", "module", "Which keyword is used to create a class in C++?", "cpp" },
                    { 16, "B", "2", "4", "8", "6", "What is the square root of 16?", "maths" },
                    { 17, "B", "10", "20", "30", "40", "What is 10% of 200?", "maths" },
                    { 18, "C", "10", "20", "21", "24", "What is 3 × 7?", "maths" },
                    { 19, "B", "Africa", "Asia", "Europe", "North America", "Which continent is the largest by area?", "world" },
                    { 20, "C", "Atlantic Ocean", "Indian Ocean", "Pacific Ocean", "Arctic Ocean", "Which ocean is the deepest?", "world" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Topic",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Topic",
                value: "General");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Topic",
                value: "General");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Topic",
                value: "General");
        }
    }
}
