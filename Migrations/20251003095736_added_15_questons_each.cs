using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Quiz_platfrom.Migrations
{
    /// <inheritdoc />
    public partial class added_15_questons_each : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "OptionA", "OptionB", "OptionC", "OptionD", "Ques", "Topic" },
                values: new object[,]
                {
                    { 60, "C", "color", "background", "background-color", "bg-color", "Which property in CSS is used to change the background color of an element?", "css" },
                    { 61, "B", "text-size", "font-size", "text-style", "font-style", "Which CSS property controls the text size?", "css" },
                    { 62, "B", "text-weight", "font-weight", "bold", "font-bold", "Which property is used to make text bold in CSS?", "css" },
                    { 63, "B", "text-family", "font-family", "font-style", "font-weight", "Which CSS property changes the font of text?", "css" },
                    { 64, "B", "letter-spacing", "line-height", "word-spacing", "text-spacing", "Which property is used to set the spacing between lines of text?", "css" },
                    { 65, "A", "text-decoration", "text-underline", "underline", "font-decoration", "Which CSS property is used to underline text?", "css" },
                    { 66, "A", "order", "flex-order", "position", "arrange", "Which property in CSS changes the order of elements in flexbox?", "css" },
                    { 67, "C", "display", "visible", "visibility", "show", "Which CSS property controls the visibility of an element?", "css" },
                    { 68, "B", "position", "z-index", "stack", "layer", "Which property is used to control the z-axis order of elements?", "css" },
                    { 69, "B", "margin", "padding", "border-spacing", "gap", "Which property sets the space inside an element, between the content and the border?", "css" },
                    { 70, "C", "padding", "spacing", "margin", "border-gap", "Which CSS property sets the space outside an element’s border?", "css" },
                    { 71, "B", "display: none", "visibility: hidden", "opacity: 0", "hidden: true", "Which property is used to make an element hidden but still take up space?", "css" },
                    { 72, "C", "px", "em", "rem", "%", "Which CSS unit is relative to the root element’s font size?", "css" },
                    { 73, "B", "text-style", "text-shadow", "box-shadow", "shadow-text", "Which property is used to apply shadow to text?", "css" },
                    { 74, "C", "border-round", "corner-radius", "border-radius", "radius", "Which CSS property is used to set rounded corners?", "css" },
                    { 75, "A", ".", "->", "::", "=>", "Which operator is used to access members of a class in C++?", "c++" },
                    { 76, "B", ".", "->", "::", "&", "Which operator is used with a pointer to access class members?", "c++" },
                    { 77, "A", "const", "static", "final", "constant", "Which keyword is used to define a constant in C++?", "c++" },
                    { 78, "B", "start()", "main()", "program()", "init()", "Which function is the entry point of a C++ program?", "c++" },
                    { 79, "B", "stdio.h", "iostream", "fstream", "stdlib.h", "Which header file is required for input and output in C++?", "c++" },
                    { 80, "B", "#", "//", "/*", "--", "Which symbol is used for single-line comments in C++?", "c++" },
                    { 81, "C", "class", "object", "new", "create", "Which keyword is used to create an object in C++?", "c++" },
                    { 82, "B", "Encapsulation", "Inheritance", "Abstraction", "Polymorphism", "Which concept allows reusing code in the form of classes?", "c++" },
                    { 83, "B", "<<", ">>", "=", "->", "Which operator is overloaded for input in C++?", "c++" },
                    { 84, "A", "<<", ">>", "::", "&&", "Which operator is overloaded for output in C++?", "c++" },
                    { 85, "C", "Inheritance", "Polymorphism", "Overloading", "Encapsulation", "Which feature of OOP allows the same function name with different parameters?", "c++" },
                    { 86, "B", "object", "class", "struct", "define", "Which keyword is used to define a class in C++?", "c++" },
                    { 87, "C", "malloc", "alloc", "new", "create", "Which operator is used to allocate memory dynamically in C++?", "c++" },
                    { 88, "A", "delete", "free", "remove", "dispose", "Which operator is used to free dynamically allocated memory in C++?", "c++" },
                    { 89, "D", "int", "float", "string", "number", "Which of the following is not a valid C++ data type?", "c++" },
                    { 90, "B", "Stack", "Queue", "Tree", "Graph", "Which data structure uses FIFO (first-in, first-out)?", "programming" },
                    { 91, "A", "Application Programming Interface", "Automated Program Interaction", "Application Private Instance", "Active Process Interface", "What does 'API' stand for?", "programming" },
                    { 92, "C", "Bubble Sort", "Insertion Sort", "Quick Sort", "Selection Sort", "Which sorting algorithm has average-case time complexity O(n log n)?", "programming" },
                    { 93, "B", "Encapsulation", "Modularity", "Polymorphism", "Normalization", "Which principle describes breaking a program into small, reusable pieces?", "programming" },
                    { 94, "C", "200", "400", "404", "500", "Which HTTP status code means 'Not Found'?", "programming" },
                    { 95, "B", "git init", "git branch <name>", "git push", "git merge", "In Git, which command creates a new local branch?", "programming" },
                    { 96, "C", "POST", "PATCH", "PUT", "CONNECT", "Which HTTP verb is idempotent?", "programming" },
                    { 97, "C", "Functional Programming", "Procedural Programming", "Object-Oriented Programming", "Declarative Programming", "Which paradigm focuses on objects that contain data and behavior?", "programming" },
                    { 98, "C", "PostgreSQL", "MySQL", "MongoDB", "SQLite", "Which of these is a NoSQL database?", "programming" },
                    { 99, "B", "Factory", "Singleton", "Observer", "Adapter", "Which design pattern ensures a class has only one instance?", "programming" },
                    { 100, "B", "Test full system performance", "Verify individual units of code work correctly", "Replace code review", "Test database migrations", "What is the primary purpose of unit tests?", "programming" },
                    { 101, "B", "HTML", "CSS", "JavaScript", "C#", "Which language is primarily used for styling web pages?", "programming" },
                    { 102, "C", "Basic Auth", "Cookie-based Auth", "Token-based Auth (e.g., JWT)", "API Key in URL", "Which method of authentication is based on tokens typically sent in headers?", "programming" },
                    { 103, "B", "O(1)", "O(n)", "O(n^2)", "O(log n)", "Which complexity class describes algorithms that run in linear time?", "programming" },
                    { 104, "B", "String concatenation to build queries", "Using ORMs or parameterized queries", "Allowing user input in SQL directly", "Storing DB credentials in source code", "Which technique helps prevent SQL injection?", "programming" },
                    { 105, "A", "cos(x)", "-cos(x)", "sin(x)", "-sin(x)", "What is the derivative of sin(x)?", "maths" },
                    { 106, "B", "54", "56", "58", "48", "What is 7 × 8?", "maths" },
                    { 107, "B", "2.14", "3.14", "4.13", "3.41", "What is the value of π (pi) approximately?", "maths" },
                    { 108, "A", "x = 4", "x = 5", "x = 6", "x = 3", "What is the solution to the equation 2x + 3 = 11?", "maths" },
                    { 109, "B", "2πr", "πr^2", "πr", "πr^3", "What is the area of a circle with radius r?", "maths" },
                    { 110, "C", "30°", "60°", "90°", "120°", "If angles of a triangle are 30° and 60°, what is the third angle?", "maths" },
                    { 111, "C", "9", "10", "11", "13", "What is the next prime after 7?", "maths" },
                    { 112, "C", "10", "11", "12", "14", "What is the square root of 144?", "maths" },
                    { 113, "A", "360°", "180°", "270°", "540°", "What is the sum of interior angles of a quadrilateral?", "maths" },
                    { 114, "B", "3/4", "√2", "5", "0.25", "Which number is irrational?", "maths" },
                    { 115, "B", "25", "30", "35", "40", "What is 15% of 200?", "maths" },
                    { 116, "A", "Pythagorean theorem", "Sine rule", "Cosine rule", "Arithmetic mean", "Which property describes a right-angled triangle?", "maths" },
                    { 117, "C", "60", "100", "120", "720", "What is the factorial of 5 (5!)?", "maths" },
                    { 118, "A", "101", "110", "100", "111", "What is the binary representation of decimal 5?", "maths" },
                    { 119, "A", "7", "6", "8", "5", "What is the median of the set {2, 5, 7, 10, 12}?", "maths" },
                    { 120, "A", "$", "#", "@", "&", "Which symbol is used to access jQuery?", "jquery" },
                    { 121, "B", "display()", "hide()", "invisible()", "toggle()", "Which jQuery method is used to hide elements?", "jquery" },
                    { 122, "B", "window.onload()", "$(document).ready()", "document.onload()", "ready(document)", "Which jQuery function runs code when the DOM is ready?", "jquery" },
                    { 123, "A", "val()", "text()", "html()", "attr()", "Which method is used to get or set the value of an input field in jQuery?", "jquery" },
                    { 124, "A", "css()", "style()", "setStyle()", "addStyle()", "Which jQuery method is used to change the CSS of an element?", "jquery" },
                    { 125, "A", "addClass()", "setClass()", "insertClass()", "pushClass()", "Which method is used to add a class to an element in jQuery?", "jquery" },
                    { 126, "B", "delete()", "remove()", "clear()", "destroy()", "Which method removes a selected element from the DOM in jQuery?", "jquery" },
                    { 127, "C", "fade()", "slide()", "toggle()", "switch()", "Which jQuery method toggles between hide and show?", "jquery" },
                    { 128, "A", "on()", "bindEvent()", "attach()", "addEvent()", "Which jQuery method attaches an event handler?", "jquery" },
                    { 129, "B", "pause()", "stop()", "end()", "halt()", "Which jQuery method is used to stop animations?", "jquery" },
                    { 130, "A", "fadeIn()", "show()", "fadeToggle()", "fade()", "Which jQuery method fades an element in?", "jquery" },
                    { 131, "D", "load()", "fetch()", "get()", "ajax()", "Which method is used to load data from a server in jQuery?", "jquery" },
                    { 132, "C", "val()", "html()", "text()", "attr()", "Which method returns the text content of a selected element?", "jquery" },
                    { 133, "A", "preventDefault()", "stopEvent()", "stopPropagation()", "haltEvent()", "Which method is used to prevent the default action of an event?", "jquery" },
                    { 134, "B", "parents()", "parent()", "closest()", "getParent()", "Which method is used to get the parent of an element in jQuery?", "jquery" },
                    { 135, "C", "China", "USA", "Russia", "Canada", "Which is the largest country in the world by area?", "world" },
                    { 136, "B", "Monaco", "Vatican City", "San Marino", "Malta", "Which is the smallest country in the world?", "world" },
                    { 137, "B", "China", "Japan", "Korea", "Thailand", "Which country is known as the Land of the Rising Sun?", "world" },
                    { 138, "C", "Asia", "Australia", "Africa", "South America", "Which continent is the Sahara Desert located in?", "world" },
                    { 139, "B", "Amazon", "Nile", "Yangtze", "Mississippi", "Which is the longest river in the world?", "world" },
                    { 140, "B", "K2", "Everest", "Kangchenjunga", "Makalu", "Which is the tallest mountain in the world?", "world" },
                    { 141, "C", "USA", "China", "India", "Indonesia", "Which country has the largest population?", "world" },
                    { 142, "C", "Italy", "Germany", "France", "Spain", "Which country is known for the Eiffel Tower?", "world" },
                    { 143, "C", "Atlantic Ocean", "Indian Ocean", "Pacific Ocean", "Arctic Ocean", "Which ocean is the largest?", "world" },
                    { 144, "B", "England", "France", "Germany", "Spain", "Which country gifted the Statue of Liberty to the USA?", "world" },
                    { 145, "A", "Turkey", "Greece", "Egypt", "Italy", "Which country has the city of Istanbul?", "world" },
                    { 146, "B", "Mexico", "Egypt", "Peru", "India", "Which country is famous for pyramids?", "world" },
                    { 147, "A", "Yen", "Won", "Dollar", "Peso", "Which is the currency of Japan?", "world" },
                    { 148, "A", "Greenland", "Australia", "New Guinea", "Borneo", "Which is the largest island in the world?", "world" },
                    { 149, "A", "Australia", "Brazil", "South Africa", "USA", "Which country has the Great Barrier Reef?", "world" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 149);
        }
    }
}
