<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
=======
﻿using Microsoft.EntityFrameworkCore;
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f
using Quiz_platfrom.Models;

namespace Quiz_platfrom.Data {
    public class ApplicationDbContext : DbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {

        }
        public DbSet<Question> Questions { get; set; }
<<<<<<< HEAD
        public DbSet<User> Users { get; set; }    // <-- add 
=======
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Question>().HasData(
                new Question
                {
                    Id = 1,
                    Ques = "What is the capital of France?",
                    OptionA = "Berlin",
                    OptionB = "Madrid",
                    OptionC = "Paris",
                    OptionD = "Rome",
                    CorrectOption = "C",
                    Topic = "world"
                },
                new Question
                {
                    Id = 2,
                    Ques = "Which language is used in ASP.NET Core?",
                    OptionA = "C++",
                    OptionB = "C#",
                    OptionC = "Java",
                    OptionD = "Python",
                    CorrectOption = "B",
                    Topic = "programming "
                },
                new Question
                {
                    Id = 3,
                    Ques = "What is 2 + 2?",
                    OptionA = "3",
                    OptionB = "4",
                    OptionC = "5",
                    OptionD = "22",
                    CorrectOption = "B",
                    Topic = "maths"
                },
                // CSS Questions
                new Question
                {
                    Id = 21,
                    Ques = "Which property is used to change text color in CSS?",
                    OptionA = "color",
                    OptionB = "background-color",
                    OptionC = "font-color",
                    OptionD = "text-color",
                    CorrectOption = "A",
                    Topic = "css"
                },
                new Question
                {
                    Id = 22,
                    Ques = "Which symbol is used for ID selector in CSS?",
                    OptionA = "#",
                    OptionB = ".",
                    OptionC = "@",
                    OptionD = "$",
                    CorrectOption = "A",
                    Topic = "css"
                },
                new Question
                {
<<<<<<< HEAD
                    Id = 23,
=======
                    Id =23,
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f
                    Ques = "What does CSS stand for?",
                    OptionA = "Creative Style System",
                    OptionB = "Cascading Style Sheets",
                    OptionC = "Colorful Style Syntax",
                    OptionD = "Computer Style Sheets",
                    CorrectOption = "B",
                    Topic = "css"
                },

                // Bootstrap
                new Question
                {
                    Id = 24,
                    Ques = "Bootstrap is mainly used for?",
                    OptionA = "Responsive Design",
                    OptionB = "Back-end Development",
                    OptionC = "Database Management",
                    OptionD = "Networking",
                    CorrectOption = "A",
                    Topic = "bootstrap"
                },
                new Question
                {
                    Id = 25,
                    Ques = "Which Bootstrap class makes text bold?",
                    OptionA = "fw-bold",
                    OptionB = "text-bold",
                    OptionC = "bold-text",
                    OptionD = "strong",
                    CorrectOption = "A",
                    Topic = "bootstrap"
                },
                new Question
                {
                    Id = 26,
                    Ques = "Bootstrap uses which grid system?",
                    OptionA = "12-column grid",
                    OptionB = "10-column grid",
                    OptionC = "8-column grid",
                    OptionD = "6-column grid",
                    CorrectOption = "A",
                    Topic = "bootstrap"
                },

                // jQuery
                new Question
                {
                    Id = 27,
                    Ques = "What is jQuery primarily used for?",
                    OptionA = "Server-side scripting",
                    OptionB = "Simplifying JavaScript and DOM manipulation",
                    OptionC = "Database queries",
                    OptionD = "Styling pages",
                    CorrectOption = "B",
                    Topic = "jquery"
                },
                new Question
                {
                    Id = 28,
                    Ques = "Which symbol is used in jQuery?",
                    OptionA = "$",
                    OptionB = "#",
                    OptionC = "&",
                    OptionD = "%",
                    CorrectOption = "A",
                    Topic = "jquery"
                },
                new Question
                {
                    Id = 29,
                    Ques = "Which function is used to run code after DOM is ready?",
                    OptionA = "$(document).ready()",
                    OptionB = "window.onload()",
                    OptionC = "document.onload()",
                    OptionD = "ready(document)",
                    CorrectOption = "A",
                    Topic = "jquery"
                },

                // C++
                new Question
                {
                    Id = 30,
                    Ques = "Which of these is a valid C++ data type?",
                    OptionA = "int",
                    OptionB = "number",
                    OptionC = "float64",
                    OptionD = "decimal",
                    CorrectOption = "A",
                    Topic = "cpp"
                },
                new Question
                {
                    Id = 31,
                    Ques = "Which operator is used to access class members in C++?",
                    OptionA = ".",
                    OptionB = "->",
                    OptionC = "::",
                    OptionD = "#",
                    CorrectOption = "A",
                    Topic = "cpp"
                },
                new Question
                {
                    Id = 32,
                    Ques = "Which keyword is used to create a class in C++?",
                    OptionA = "class",
                    OptionB = "struct",
                    OptionC = "define",
                    OptionD = "module",
                    CorrectOption = "A",
                    Topic = "cpp"
                },

                // Maths
                new Question
                {
                    Id = 33,
                    Ques = "What is the square root of 16?",
                    OptionA = "2",
                    OptionB = "4",
                    OptionC = "8",
                    OptionD = "6",
                    CorrectOption = "B",
                    Topic = "maths"
                },
                new Question
                {
                    Id = 34,
                    Ques = "What is 10% of 200?",
                    OptionA = "10",
                    OptionB = "20",
                    OptionC = "30",
                    OptionD = "40",
                    CorrectOption = "B",
                    Topic = "maths"
                },
                new Question
                {
                    Id = 35,
                    Ques = "What is 3 × 7?",
                    OptionA = "10",
                    OptionB = "20",
                    OptionC = "21",
                    OptionD = "24",
                    CorrectOption = "C",
                    Topic = "maths"
                },

                // World / General
                new Question
                {
                    Id = 36,
                    Ques = "Which continent is the largest by area?",
                    OptionA = "Africa",
                    OptionB = "Asia",
                    OptionC = "Europe",
                    OptionD = "North America",
                    CorrectOption = "B",
                    Topic = "world"
                },
                new Question
                {
                    Id = 37,
                    Ques = "Which ocean is the deepest?",
                    OptionA = "Atlantic Ocean",
                    OptionB = "Indian Ocean",
                    OptionC = "Pacific Ocean",
                    OptionD = "Arctic Ocean",
                    CorrectOption = "C",
                    Topic = "world"
                },
// Bootstrap Questions (Id 45–59)
new Question
{
    Id = 45,
    Ques = "Which class in Bootstrap is used to create a responsive container?",
    OptionA = "container",
    OptionB = "container-fluid",
    OptionC = "container-responsive",
    OptionD = "container-md",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 46,
    Ques = "Which class in Bootstrap adds padding on all sides?",
    OptionA = "m-3",
    OptionB = "p-3",
    OptionC = "pt-3",
    OptionD = "pl-3",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 47,
    Ques = "Which class in Bootstrap is used to create a button?",
    OptionA = "btn",
    OptionB = "button",
    OptionC = "btn-style",
    OptionD = "input-btn",
    CorrectOption = "A",
    Topic = "bootstrap"
},
new Question
{
    Id = 48,
    Ques = "Which class in Bootstrap makes a button green?",
    OptionA = "btn-primary",
    OptionB = "btn-success",
    OptionC = "btn-green",
    OptionD = "btn-secondary",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 49,
    Ques = "Which class in Bootstrap is used for a navigation bar?",
    OptionA = "nav",
    OptionB = "navbar",
    OptionC = "navigation",
    OptionD = "nav-bar",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 50,
    Ques = "Bootstrap grid system is based on how many columns?",
    OptionA = "10",
    OptionB = "12",
    OptionC = "8",
    OptionD = "16",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 51,
    Ques = "Which class hides an element only on small devices?",
    OptionA = "d-none d-sm-block",
    OptionB = "d-sm-none",
    OptionC = "invisible-sm",
    OptionD = "hidden-sm",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 52,
    Ques = "Which class in Bootstrap centers text?",
    OptionA = "align-center",
    OptionB = "center",
    OptionC = "text-center",
    OptionD = "text-align",
    CorrectOption = "C",
    Topic = "bootstrap"
},
new Question
{
    Id = 53,
    Ques = "Which class in Bootstrap makes an image responsive?",
    OptionA = "img-responsive",
    OptionB = "img-fluid",
    OptionC = "img-scale",
    OptionD = "responsive-img",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 54,
    Ques = "Which class in Bootstrap creates a table with borders?",
    OptionA = "table-bordered",
    OptionB = "table-border",
    OptionC = "table-outline",
    OptionD = "bordered-table",
    CorrectOption = "A",
    Topic = "bootstrap"
},
new Question
{
    Id = 55,
    Ques = "Which class in Bootstrap creates a dark-themed navbar?",
    OptionA = "navbar-dark",
    OptionB = "navbar-black",
    OptionC = "navbar-secondary",
    OptionD = "nav-dark",
    CorrectOption = "A",
    Topic = "bootstrap"
},
new Question
{
    Id = 56,
    Ques = "Which class in Bootstrap fixes a navbar at the top?",
    OptionA = "fixed-navbar",
    OptionB = "navbar-fixed-top",
    OptionC = "fixed-top",
    OptionD = "navbar-sticky",
    CorrectOption = "C",
    Topic = "bootstrap"
},
new Question
{
    Id = 57,
    Ques = "Which class is used to add a badge in Bootstrap?",
    OptionA = "label",
    OptionB = "badge",
    OptionC = "tag",
    OptionD = "pill",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 58,
    Ques = "Which class in Bootstrap makes text muted?",
    OptionA = "text-secondary",
    OptionB = "text-muted",
    OptionC = "muted",
    OptionD = "text-grey",
    CorrectOption = "B",
    Topic = "bootstrap"
},
new Question
{
    Id = 59,
    Ques = "Which class in Bootstrap creates a responsive table?",
    OptionA = "table-responsive",
    OptionB = "table-fluid",
    OptionC = "responsive-table",
    OptionD = "table-adaptive",
    CorrectOption = "A",
    Topic = "bootstrap"
},
// CSS Questions (Id 60–74)
new Question
{
    Id = 60,
    Ques = "Which property in CSS is used to change the background color of an element?",
    OptionA = "color",
    OptionB = "background",
    OptionC = "background-color",
    OptionD = "bg-color",
    CorrectOption = "C",
    Topic = "css"
},
new Question
{
    Id = 61,
    Ques = "Which CSS property controls the text size?",
    OptionA = "text-size",
    OptionB = "font-size",
    OptionC = "text-style",
    OptionD = "font-style",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 62,
    Ques = "Which property is used to make text bold in CSS?",
    OptionA = "text-weight",
    OptionB = "font-weight",
    OptionC = "bold",
    OptionD = "font-bold",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 63,
    Ques = "Which CSS property changes the font of text?",
    OptionA = "text-family",
    OptionB = "font-family",
    OptionC = "font-style",
    OptionD = "font-weight",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 64,
    Ques = "Which property is used to set the spacing between lines of text?",
    OptionA = "letter-spacing",
    OptionB = "line-height",
    OptionC = "word-spacing",
    OptionD = "text-spacing",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 65,
    Ques = "Which CSS property is used to underline text?",
    OptionA = "text-decoration",
    OptionB = "text-underline",
    OptionC = "underline",
    OptionD = "font-decoration",
    CorrectOption = "A",
    Topic = "css"
},
new Question
{
    Id = 66,
    Ques = "Which property in CSS changes the order of elements in flexbox?",
    OptionA = "order",
    OptionB = "flex-order",
    OptionC = "position",
    OptionD = "arrange",
    CorrectOption = "A",
    Topic = "css"
},
new Question
{
    Id = 67,
    Ques = "Which CSS property controls the visibility of an element?",
    OptionA = "display",
    OptionB = "visible",
    OptionC = "visibility",
    OptionD = "show",
    CorrectOption = "C",
    Topic = "css"
},
new Question
{
    Id = 68,
    Ques = "Which property is used to control the z-axis order of elements?",
    OptionA = "position",
    OptionB = "z-index",
    OptionC = "stack",
    OptionD = "layer",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 69,
    Ques = "Which property sets the space inside an element, between the content and the border?",
    OptionA = "margin",
    OptionB = "padding",
    OptionC = "border-spacing",
    OptionD = "gap",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 70,
    Ques = "Which CSS property sets the space outside an element’s border?",
    OptionA = "padding",
    OptionB = "spacing",
    OptionC = "margin",
    OptionD = "border-gap",
    CorrectOption = "C",
    Topic = "css"
},
new Question
{
    Id = 71,
    Ques = "Which property is used to make an element hidden but still take up space?",
    OptionA = "display: none",
    OptionB = "visibility: hidden",
    OptionC = "opacity: 0",
    OptionD = "hidden: true",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 72,
    Ques = "Which CSS unit is relative to the root element’s font size?",
    OptionA = "px",
    OptionB = "em",
    OptionC = "rem",
    OptionD = "%",
    CorrectOption = "C",
    Topic = "css"
},
new Question
{
    Id = 73,
    Ques = "Which property is used to apply shadow to text?",
    OptionA = "text-style",
    OptionB = "text-shadow",
    OptionC = "box-shadow",
    OptionD = "shadow-text",
    CorrectOption = "B",
    Topic = "css"
},
new Question
{
    Id = 74,
    Ques = "Which CSS property is used to set rounded corners?",
    OptionA = "border-round",
    OptionB = "corner-radius",
    OptionC = "border-radius",
    OptionD = "radius",
    CorrectOption = "C",
    Topic = "css"
},
// C++ Questions (Id 75–89)
new Question
{
    Id = 75,
    Ques = "Which operator is used to access members of a class in C++?",
    OptionA = ".",
    OptionB = "->",
    OptionC = "::",
    OptionD = "=>",
    CorrectOption = "A",
    Topic = "c++"
},
new Question
{
    Id = 76,
    Ques = "Which operator is used with a pointer to access class members?",
    OptionA = ".",
    OptionB = "->",
    OptionC = "::",
    OptionD = "&",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 77,
    Ques = "Which keyword is used to define a constant in C++?",
    OptionA = "const",
    OptionB = "static",
    OptionC = "final",
    OptionD = "constant",
    CorrectOption = "A",
    Topic = "c++"
},
new Question
{
    Id = 78,
    Ques = "Which function is the entry point of a C++ program?",
    OptionA = "start()",
    OptionB = "main()",
    OptionC = "program()",
    OptionD = "init()",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 79,
    Ques = "Which header file is required for input and output in C++?",
    OptionA = "stdio.h",
    OptionB = "iostream",
    OptionC = "fstream",
    OptionD = "stdlib.h",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 80,
    Ques = "Which symbol is used for single-line comments in C++?",
    OptionA = "#",
    OptionB = "//",
    OptionC = "/*",
    OptionD = "--",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 81,
    Ques = "Which keyword is used to create an object in C++?",
    OptionA = "class",
    OptionB = "object",
    OptionC = "new",
    OptionD = "create",
    CorrectOption = "C",
    Topic = "c++"
},
new Question
{
    Id = 82,
    Ques = "Which concept allows reusing code in the form of classes?",
    OptionA = "Encapsulation",
    OptionB = "Inheritance",
    OptionC = "Abstraction",
    OptionD = "Polymorphism",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 83,
    Ques = "Which operator is overloaded for input in C++?",
    OptionA = "<<",
    OptionB = ">>",
    OptionC = "=",
    OptionD = "->",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 84,
    Ques = "Which operator is overloaded for output in C++?",
    OptionA = "<<",
    OptionB = ">>",
    OptionC = "::",
    OptionD = "&&",
    CorrectOption = "A",
    Topic = "c++"
},
new Question
{
    Id = 85,
    Ques = "Which feature of OOP allows the same function name with different parameters?",
    OptionA = "Inheritance",
    OptionB = "Polymorphism",
    OptionC = "Overloading",
    OptionD = "Encapsulation",
    CorrectOption = "C",
    Topic = "c++"
},
new Question
{
    Id = 86,
    Ques = "Which keyword is used to define a class in C++?",
    OptionA = "object",
    OptionB = "class",
    OptionC = "struct",
    OptionD = "define",
    CorrectOption = "B",
    Topic = "c++"
},
new Question
{
    Id = 87,
    Ques = "Which operator is used to allocate memory dynamically in C++?",
    OptionA = "malloc",
    OptionB = "alloc",
    OptionC = "new",
    OptionD = "create",
    CorrectOption = "C",
    Topic = "c++"
},
new Question
{
    Id = 88,
    Ques = "Which operator is used to free dynamically allocated memory in C++?",
    OptionA = "delete",
    OptionB = "free",
    OptionC = "remove",
    OptionD = "dispose",
    CorrectOption = "A",
    Topic = "c++"
},
new Question
{
    Id = 89,
    Ques = "Which of the following is not a valid C++ data type?",
    OptionA = "int",
    OptionB = "float",
    OptionC = "string",
    OptionD = "number",
    CorrectOption = "D",
    Topic = "c++"
},
// Programming Questions (Id 90–104)
new Question
{
    Id = 90,
    Ques = "Which data structure uses FIFO (first-in, first-out)?",
    OptionA = "Stack",
    OptionB = "Queue",
    OptionC = "Tree",
    OptionD = "Graph",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 91,
    Ques = "What does 'API' stand for?",
    OptionA = "Application Programming Interface",
    OptionB = "Automated Program Interaction",
    OptionC = "Application Private Instance",
    OptionD = "Active Process Interface",
    CorrectOption = "A",
    Topic = "programming"
},
new Question
{
    Id = 92,
    Ques = "Which sorting algorithm has average-case time complexity O(n log n)?",
    OptionA = "Bubble Sort",
    OptionB = "Insertion Sort",
    OptionC = "Quick Sort",
    OptionD = "Selection Sort",
    CorrectOption = "C",
    Topic = "programming"
},
new Question
{
    Id = 93,
    Ques = "Which principle describes breaking a program into small, reusable pieces?",
    OptionA = "Encapsulation",
    OptionB = "Modularity",
    OptionC = "Polymorphism",
    OptionD = "Normalization",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 94,
    Ques = "Which HTTP status code means 'Not Found'?",
    OptionA = "200",
    OptionB = "400",
    OptionC = "404",
    OptionD = "500",
    CorrectOption = "C",
    Topic = "programming"
},
new Question
{
    Id = 95,
    Ques = "In Git, which command creates a new local branch?",
    OptionA = "git init",
    OptionB = "git branch <name>",
    OptionC = "git push",
    OptionD = "git merge",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 96,
    Ques = "Which HTTP verb is idempotent?",
    OptionA = "POST",
    OptionB = "PATCH",
    OptionC = "PUT",
    OptionD = "CONNECT",
    CorrectOption = "C",
    Topic = "programming"
},
new Question
{
    Id = 97,
    Ques = "Which paradigm focuses on objects that contain data and behavior?",
    OptionA = "Functional Programming",
    OptionB = "Procedural Programming",
    OptionC = "Object-Oriented Programming",
    OptionD = "Declarative Programming",
    CorrectOption = "C",
    Topic = "programming"
},
new Question
{
    Id = 98,
    Ques = "Which of these is a NoSQL database?",
    OptionA = "PostgreSQL",
    OptionB = "MySQL",
    OptionC = "MongoDB",
    OptionD = "SQLite",
    CorrectOption = "C",
    Topic = "programming"
},
new Question
{
    Id = 99,
    Ques = "Which design pattern ensures a class has only one instance?",
    OptionA = "Factory",
    OptionB = "Singleton",
    OptionC = "Observer",
    OptionD = "Adapter",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 100,
    Ques = "What is the primary purpose of unit tests?",
    OptionA = "Test full system performance",
    OptionB = "Verify individual units of code work correctly",
    OptionC = "Replace code review",
    OptionD = "Test database migrations",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 101,
    Ques = "Which language is primarily used for styling web pages?",
    OptionA = "HTML",
    OptionB = "CSS",
    OptionC = "JavaScript",
    OptionD = "C#",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 102,
    Ques = "Which method of authentication is based on tokens typically sent in headers?",
    OptionA = "Basic Auth",
    OptionB = "Cookie-based Auth",
    OptionC = "Token-based Auth (e.g., JWT)",
    OptionD = "API Key in URL",
    CorrectOption = "C",
    Topic = "programming"
},
new Question
{
    Id = 103,
    Ques = "Which complexity class describes algorithms that run in linear time?",
    OptionA = "O(1)",
    OptionB = "O(n)",
    OptionC = "O(n^2)",
    OptionD = "O(log n)",
    CorrectOption = "B",
    Topic = "programming"
},
new Question
{
    Id = 104,
    Ques = "Which technique helps prevent SQL injection?",
    OptionA = "String concatenation to build queries",
    OptionB = "Using ORMs or parameterized queries",
    OptionC = "Allowing user input in SQL directly",
    OptionD = "Storing DB credentials in source code",
    CorrectOption = "B",
    Topic = "programming"
},

// Maths Questions (Id 105–119)
new Question
{
    Id = 105,
    Ques = "What is the derivative of sin(x)?",
    OptionA = "cos(x)",
    OptionB = "-cos(x)",
    OptionC = "sin(x)",
    OptionD = "-sin(x)",
    CorrectOption = "A",
    Topic = "maths"
},
new Question
{
    Id = 106,
    Ques = "What is 7 × 8?",
    OptionA = "54",
    OptionB = "56",
    OptionC = "58",
    OptionD = "48",
    CorrectOption = "B",
    Topic = "maths"
},
new Question
{
    Id = 107,
    Ques = "What is the value of π (pi) approximately?",
    OptionA = "2.14",
    OptionB = "3.14",
    OptionC = "4.13",
    OptionD = "3.41",
    CorrectOption = "B",
    Topic = "maths"
},
new Question
{
    Id = 108,
    Ques = "What is the solution to the equation 2x + 3 = 11?",
    OptionA = "x = 4",
    OptionB = "x = 5",
    OptionC = "x = 6",
    OptionD = "x = 3",
    CorrectOption = "A",
    Topic = "maths"
},
new Question
{
    Id = 109,
    Ques = "What is the area of a circle with radius r?",
    OptionA = "2πr",
    OptionB = "πr^2",
    OptionC = "πr",
    OptionD = "πr^3",
    CorrectOption = "B",
    Topic = "maths"
},
new Question
{
    Id = 110,
    Ques = "If angles of a triangle are 30° and 60°, what is the third angle?",
    OptionA = "30°",
    OptionB = "60°",
    OptionC = "90°",
    OptionD = "120°",
    CorrectOption = "C",
    Topic = "maths"
},
new Question
{
    Id = 111,
    Ques = "What is the next prime after 7?",
    OptionA = "9",
    OptionB = "10",
    OptionC = "11",
    OptionD = "13",
    CorrectOption = "C",
    Topic = "maths"
},
new Question
{
    Id = 112,
    Ques = "What is the square root of 144?",
    OptionA = "10",
    OptionB = "11",
    OptionC = "12",
    OptionD = "14",
    CorrectOption = "C",
    Topic = "maths"
},
new Question
{
    Id = 113,
    Ques = "What is the sum of interior angles of a quadrilateral?",
    OptionA = "360°",
    OptionB = "180°",
    OptionC = "270°",
    OptionD = "540°",
    CorrectOption = "A",
    Topic = "maths"
},
new Question
{
    Id = 114,
    Ques = "Which number is irrational?",
    OptionA = "3/4",
    OptionB = "√2",
    OptionC = "5",
    OptionD = "0.25",
    CorrectOption = "B",
    Topic = "maths"
},
new Question
{
    Id = 115,
    Ques = "What is 15% of 200?",
    OptionA = "25",
    OptionB = "30",
    OptionC = "35",
    OptionD = "40",
    CorrectOption = "B",
    Topic = "maths"
},
new Question
{
    Id = 116,
    Ques = "Which property describes a right-angled triangle?",
    OptionA = "Pythagorean theorem",
    OptionB = "Sine rule",
    OptionC = "Cosine rule",
    OptionD = "Arithmetic mean",
    CorrectOption = "A",
    Topic = "maths"
},
new Question
{
    Id = 117,
    Ques = "What is the factorial of 5 (5!)?",
    OptionA = "60",
    OptionB = "100",
    OptionC = "120",
    OptionD = "720",
    CorrectOption = "C",
    Topic = "maths"
},
new Question
{
    Id = 118,
    Ques = "What is the binary representation of decimal 5?",
    OptionA = "101",
    OptionB = "110",
    OptionC = "100",
    OptionD = "111",
    CorrectOption = "A",
    Topic = "maths"
},
new Question
{
    Id = 119,
    Ques = "What is the median of the set {2, 5, 7, 10, 12}?",
    OptionA = "7",
    OptionB = "6",
    OptionC = "8",
    OptionD = "5",
    CorrectOption = "A",
    Topic = "maths"
},
// jQuery Questions (Id 120–134)
new Question
{
    Id = 120,
    Ques = "Which symbol is used to access jQuery?",
    OptionA = "$",
    OptionB = "#",
    OptionC = "@",
    OptionD = "&",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 121,
    Ques = "Which jQuery method is used to hide elements?",
    OptionA = "display()",
    OptionB = "hide()",
    OptionC = "invisible()",
    OptionD = "toggle()",
    CorrectOption = "B",
    Topic = "jquery"
},
new Question
{
    Id = 122,
    Ques = "Which jQuery function runs code when the DOM is ready?",
    OptionA = "window.onload()",
    OptionB = "$(document).ready()",
    OptionC = "document.onload()",
    OptionD = "ready(document)",
    CorrectOption = "B",
    Topic = "jquery"
},
new Question
{
    Id = 123,
    Ques = "Which method is used to get or set the value of an input field in jQuery?",
    OptionA = "val()",
    OptionB = "text()",
    OptionC = "html()",
    OptionD = "attr()",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 124,
    Ques = "Which jQuery method is used to change the CSS of an element?",
    OptionA = "css()",
    OptionB = "style()",
    OptionC = "setStyle()",
    OptionD = "addStyle()",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 125,
    Ques = "Which method is used to add a class to an element in jQuery?",
    OptionA = "addClass()",
    OptionB = "setClass()",
    OptionC = "insertClass()",
    OptionD = "pushClass()",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 126,
    Ques = "Which method removes a selected element from the DOM in jQuery?",
    OptionA = "delete()",
    OptionB = "remove()",
    OptionC = "clear()",
    OptionD = "destroy()",
    CorrectOption = "B",
    Topic = "jquery"
},
new Question
{
    Id = 127,
    Ques = "Which jQuery method toggles between hide and show?",
    OptionA = "fade()",
    OptionB = "slide()",
    OptionC = "toggle()",
    OptionD = "switch()",
    CorrectOption = "C",
    Topic = "jquery"
},
new Question
{
    Id = 128,
    Ques = "Which jQuery method attaches an event handler?",
    OptionA = "on()",
    OptionB = "bindEvent()",
    OptionC = "attach()",
    OptionD = "addEvent()",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 129,
    Ques = "Which jQuery method is used to stop animations?",
    OptionA = "pause()",
    OptionB = "stop()",
    OptionC = "end()",
    OptionD = "halt()",
    CorrectOption = "B",
    Topic = "jquery"
},
new Question
{
    Id = 130,
    Ques = "Which jQuery method fades an element in?",
    OptionA = "fadeIn()",
    OptionB = "show()",
    OptionC = "fadeToggle()",
    OptionD = "fade()",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 131,
    Ques = "Which method is used to load data from a server in jQuery?",
    OptionA = "load()",
    OptionB = "fetch()",
    OptionC = "get()",
    OptionD = "ajax()",
    CorrectOption = "D",
    Topic = "jquery"
},
new Question
{
    Id = 132,
    Ques = "Which method returns the text content of a selected element?",
    OptionA = "val()",
    OptionB = "html()",
    OptionC = "text()",
    OptionD = "attr()",
    CorrectOption = "C",
    Topic = "jquery"
},
new Question
{
    Id = 133,
    Ques = "Which method is used to prevent the default action of an event?",
    OptionA = "preventDefault()",
    OptionB = "stopEvent()",
    OptionC = "stopPropagation()",
    OptionD = "haltEvent()",
    CorrectOption = "A",
    Topic = "jquery"
},
new Question
{
    Id = 134,
    Ques = "Which method is used to get the parent of an element in jQuery?",
    OptionA = "parents()",
    OptionB = "parent()",
    OptionC = "closest()",
    OptionD = "getParent()",
    CorrectOption = "B",
    Topic = "jquery"
},

// World Questions (Id 135–149)
new Question
{
    Id = 135,
    Ques = "Which is the largest country in the world by area?",
    OptionA = "China",
    OptionB = "USA",
    OptionC = "Russia",
    OptionD = "Canada",
    CorrectOption = "C",
    Topic = "world"
},
new Question
{
    Id = 136,
    Ques = "Which is the smallest country in the world?",
    OptionA = "Monaco",
    OptionB = "Vatican City",
    OptionC = "San Marino",
    OptionD = "Malta",
    CorrectOption = "B",
    Topic = "world"
},
new Question
{
    Id = 137,
    Ques = "Which country is known as the Land of the Rising Sun?",
    OptionA = "China",
    OptionB = "Japan",
    OptionC = "Korea",
    OptionD = "Thailand",
    CorrectOption = "B",
    Topic = "world"
},
new Question
{
    Id = 138,
    Ques = "Which continent is the Sahara Desert located in?",
    OptionA = "Asia",
    OptionB = "Australia",
    OptionC = "Africa",
    OptionD = "South America",
    CorrectOption = "C",
    Topic = "world"
},
new Question
{
    Id = 139,
    Ques = "Which is the longest river in the world?",
    OptionA = "Amazon",
    OptionB = "Nile",
    OptionC = "Yangtze",
    OptionD = "Mississippi",
    CorrectOption = "B",
    Topic = "world"
},
new Question
{
    Id = 140,
    Ques = "Which is the tallest mountain in the world?",
    OptionA = "K2",
    OptionB = "Everest",
    OptionC = "Kangchenjunga",
    OptionD = "Makalu",
    CorrectOption = "B",
    Topic = "world"
},
new Question
{
    Id = 141,
    Ques = "Which country has the largest population?",
    OptionA = "USA",
    OptionB = "China",
    OptionC = "India",
    OptionD = "Indonesia",
    CorrectOption = "C",
    Topic = "world"
},
new Question
{
    Id = 142,
    Ques = "Which country is known for the Eiffel Tower?",
    OptionA = "Italy",
    OptionB = "Germany",
    OptionC = "France",
    OptionD = "Spain",
    CorrectOption = "C",
    Topic = "world"
},
new Question
{
    Id = 143,
    Ques = "Which ocean is the largest?",
    OptionA = "Atlantic Ocean",
    OptionB = "Indian Ocean",
    OptionC = "Pacific Ocean",
    OptionD = "Arctic Ocean",
    CorrectOption = "C",
    Topic = "world"
},
new Question
{
    Id = 144,
    Ques = "Which country gifted the Statue of Liberty to the USA?",
    OptionA = "England",
    OptionB = "France",
    OptionC = "Germany",
    OptionD = "Spain",
    CorrectOption = "B",
    Topic = "world"
},
new Question
{
    Id = 145,
    Ques = "Which country has the city of Istanbul?",
    OptionA = "Turkey",
    OptionB = "Greece",
    OptionC = "Egypt",
    OptionD = "Italy",
    CorrectOption = "A",
    Topic = "world"
},
new Question
{
    Id = 146,
    Ques = "Which country is famous for pyramids?",
    OptionA = "Mexico",
    OptionB = "Egypt",
    OptionC = "Peru",
    OptionD = "India",
    CorrectOption = "B",
    Topic = "world"
},
new Question
{
    Id = 147,
    Ques = "Which is the currency of Japan?",
    OptionA = "Yen",
    OptionB = "Won",
    OptionC = "Dollar",
    OptionD = "Peso",
    CorrectOption = "A",
    Topic = "world"
},
new Question
{
    Id = 148,
    Ques = "Which is the largest island in the world?",
    OptionA = "Greenland",
    OptionB = "Australia",
    OptionC = "New Guinea",
    OptionD = "Borneo",
    CorrectOption = "A",
    Topic = "world"
},
new Question
{
    Id = 149,
    Ques = "Which country has the Great Barrier Reef?",
    OptionA = "Australia",
    OptionB = "Brazil",
    OptionC = "South Africa",
    OptionD = "USA",
    CorrectOption = "A",
    Topic = "world"
}

<<<<<<< HEAD
            );
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Email = "admin@quiz.com",
                    DisplayName = "Admin",
                    PasswordHash = "AQAAAAIAAYagAAAAEGGfEMqRye5J5JQvQ0i3cYxkbhZ6Z5xWgN9boI+0g==" // static hash
                },
                new User
                {
                    Id = 2,
                    Email = "demo@quiz.com",
                    DisplayName = "Demo User",
                    PasswordHash = "AQAAAAIAAYagAAAAEH2N+ReFm6Jv9hhlKmAgG3QJWcoNn6jEBCc8uLZhg=="
                }
            );
        }

        public DbSet<QuizAttempt> QuizAttempts { get; set; }

=======
                 public DbSet<User> Users { get; set; }    // <-- add this
            );
        }
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f
    }
}
