using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Quiz_platfrom.Migrations
{
    /// <inheritdoc />
    public partial class added15_bootstrap_questions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "OptionA", "OptionB", "OptionC", "OptionD", "Ques", "Topic" },
                values: new object[,]
                {
                    { 45, "B", "container", "container-fluid", "container-responsive", "container-md", "Which class in Bootstrap is used to create a responsive container?", "bootstrap" },
                    { 46, "B", "m-3", "p-3", "pt-3", "pl-3", "Which class in Bootstrap adds padding on all sides?", "bootstrap" },
                    { 47, "A", "btn", "button", "btn-style", "input-btn", "Which class in Bootstrap is used to create a button?", "bootstrap" },
                    { 48, "B", "btn-primary", "btn-success", "btn-green", "btn-secondary", "Which class in Bootstrap makes a button green?", "bootstrap" },
                    { 49, "B", "nav", "navbar", "navigation", "nav-bar", "Which class in Bootstrap is used for a navigation bar?", "bootstrap" },
                    { 50, "B", "10", "12", "8", "16", "Bootstrap grid system is based on how many columns?", "bootstrap" },
                    { 51, "B", "d-none d-sm-block", "d-sm-none", "invisible-sm", "hidden-sm", "Which class hides an element only on small devices?", "bootstrap" },
                    { 52, "C", "align-center", "center", "text-center", "text-align", "Which class in Bootstrap centers text?", "bootstrap" },
                    { 53, "B", "img-responsive", "img-fluid", "img-scale", "responsive-img", "Which class in Bootstrap makes an image responsive?", "bootstrap" },
                    { 54, "A", "table-bordered", "table-border", "table-outline", "bordered-table", "Which class in Bootstrap creates a table with borders?", "bootstrap" },
                    { 55, "A", "navbar-dark", "navbar-black", "navbar-secondary", "nav-dark", "Which class in Bootstrap creates a dark-themed navbar?", "bootstrap" },
                    { 56, "C", "fixed-navbar", "navbar-fixed-top", "fixed-top", "navbar-sticky", "Which class in Bootstrap fixes a navbar at the top?", "bootstrap" },
                    { 57, "B", "label", "badge", "tag", "pill", "Which class is used to add a badge in Bootstrap?", "bootstrap" },
                    { 58, "B", "text-secondary", "text-muted", "muted", "text-grey", "Which class in Bootstrap makes text muted?", "bootstrap" },
                    { 59, "A", "table-responsive", "table-fluid", "responsive-table", "table-adaptive", "Which class in Bootstrap creates a responsive table?", "bootstrap" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 59);
        }
    }
}
