using Microsoft.EntityFrameworkCore;
using SubApp1.Models;

namespace SubApp1.DAL;

public static class DBInit
{
    public static async Task SeedAsync(IApplicationBuilder app)
    {
        await using var serviceScope = app.ApplicationServices.CreateAsyncScope();
        var context = serviceScope.ServiceProvider.GetRequiredService<QuizDbContext>();

        await context.Database.MigrateAsync();

        // Seed furniture independently so existing databases also receive it.
        FurnitureSeed.Seed(context);

        if (await context.Courses.AnyAsync())
        {
            return;
        }

        var courseOne = new Course { Name = "Web applications", Code = "ITPE3200" };
        var courseTwo = new Course { Name = "Web programming", Code = "DATA1700" };
        var courseThree = new Course { Name = "App development", Code = "DAVE3600" };

        var teacher = new User
        {
            Name = "Alice Hansen",
            UserName = "alice@hansen.no",
            NormalizedUserName = "ALICE@HANSEN.NO",
            Email = "alice@hansen.no",
            NormalizedEmail = "ALICE@HANSEN.NO"
        };
        var student = new User
        {
            Name = "Bob Johansen",
            UserName = "bob@johansen.no",
            NormalizedUserName = "BOB@JOHANSEN.NO",
            Email = "bob@johansen.no",
            NormalizedEmail = "BOB@JOHANSEN.NO"
        };

        var mvcQuiz = new Quiz
        {
            Title = "MVC basics",
            Description = "A model-view-controller quiz",
            Course = courseOne,
            CreatedByUser = teacher,
            Questions = new List<QuizQuestion>
            {
                new() { Prompt = "What does the C in MVC stand for?", CorrectAnswer = "Controller", Points = 1, Order = 1 },
                new() { Prompt = "Which keyword waits for a Task to finish?", CorrectAnswer = "await", Points = 1, Order = 2 },
                new() { Prompt = "Which HTTP method is used to delete data?", CorrectAnswer = "DELETE", Points = 2, Order = 3 },
                new() { Prompt = "What does DTO stand for?", CorrectAnswer = "Data Transfer Object", Points = 2, Order = 4 },
                new() { Prompt = "What is the responsibility of the Model in MVC?", CorrectAnswer = "To manage data and business logic", Points = 1, Order = 5 },
                new() { Prompt = "Which MVC component handles user input?", CorrectAnswer = "Controller", Points = 1, Order = 6 },
                new() { Prompt = "What is a View responsible for?", CorrectAnswer = "Displaying data to the user", Points = 1, Order = 7 },
                new() { Prompt = "Which HTTP method is commonly used to retrieve data?", CorrectAnswer = "GET", Points = 1, Order = 8 },
                new() { Prompt = "What does REST stand for?", CorrectAnswer = "Representational State Transfer", Points = 1, Order = 9 },
                new() { Prompt = "Which file is commonly used for shared Razor layouts?", CorrectAnswer = "_Layout.cshtml", Points = 1, Order = 10 }
            }
        };

        var efQuiz = new Quiz
        {
            Title = "Entity Framework",
            Description = "An EF quiz",
            Course = courseOne,
            CreatedByUser = teacher,
            Questions = new List<QuizQuestion>
            {
                new() { Prompt = "What is Entity Framework?", CorrectAnswer = "An Object Relational Mapper (ORM)", Points = 1, Order = 1 },
                new() { Prompt = "What does ORM stand for?", CorrectAnswer = "Object Relational Mapper", Points = 1, Order = 2 },
                new() { Prompt = "Which class represents a database session in EF Core?", CorrectAnswer = "DbContext", Points = 1, Order = 3 },
                new() { Prompt = "Which method saves changes to the database?", CorrectAnswer = "SaveChanges", Points = 1, Order = 4 },
                new() { Prompt = "What is a DbSet used for?", CorrectAnswer = "Representing a collection of entities", Points = 1, Order = 5 },
                new() { Prompt = "Which method retrieves all records from a DbSet?", CorrectAnswer = "ToList", Points = 1, Order = 6 },
                new() { Prompt = "What is a migration used for?", CorrectAnswer = "Updating the database schema", Points = 1, Order = 7 },
                new() { Prompt = "Which method is used to find an entity by its primary key?", CorrectAnswer = "Find", Points = 1, Order = 8 },
                new() { Prompt = "What does LINQ stand for?", CorrectAnswer = "Language Integrated Query", Points = 1, Order = 9 },
                new() { Prompt = "Which method asynchronously saves database changes?", CorrectAnswer = "SaveChangesAsync", Points = 1, Order = 10 }
            }
        };

        var reactQuiz = new Quiz
        {
            Title = "React and SPA",
            Description = "A react and SPA quiz",
            Course = courseOne,
            CreatedByUser = teacher,
            Questions = new List<QuizQuestion>
            {
                new() { Prompt = "What is React?", CorrectAnswer = "A JavaScript library for building user interfaces", Points = 1, Order = 1 },
                new() { Prompt = "What does SPA stand for?", CorrectAnswer = "Single Page Application", Points = 1, Order = 2 },
                new() { Prompt = "What is JSX?", CorrectAnswer = "A syntax extension for JavaScript", Points = 1, Order = 3 },
                new() { Prompt = "Which hook is used to manage state in a React component?", CorrectAnswer = "useState", Points = 1, Order = 4 },
                new() { Prompt = "Which hook is used for side effects?", CorrectAnswer = "useEffect", Points = 1, Order = 5 },
                new() { Prompt = "What is a React component?", CorrectAnswer = "A reusable piece of UI", Points = 1, Order = 6 },
                new() { Prompt = "What is the purpose of props?", CorrectAnswer = "To pass data between components", Points = 1, Order = 7 },
                new() { Prompt = "What is the virtual DOM?", CorrectAnswer = "A lightweight representation of the real DOM", Points = 1, Order = 8 },
                new() { Prompt = "Which command creates a new React project using Vite?", CorrectAnswer = "npm create vite", Points = 1, Order = 9 },
                new() { Prompt = "What is the purpose of React Router?", CorrectAnswer = "To handle navigation between pages", Points = 1, Order = 10 }
            }
        };

        var htmlQuiz = new Quiz
        {
            Title = "HTML and CSS",
            Description = "An HTML and CSS quiz",
            Course = courseTwo,
            CreatedByUser = teacher,
            Questions = new List<QuizQuestion>
            {
                new() { Prompt = "What does HTML stand for?", CorrectAnswer = "HyperText Markup Language", Points = 1, Order = 1 },
                new() { Prompt = "What does CSS stand for?", CorrectAnswer = "Cascading Style Sheets", Points = 1, Order = 2 },
                new() { Prompt = "Which HTML element creates a hyperlink?", CorrectAnswer = "a", Points = 1, Order = 3 },
                new() { Prompt = "Which HTML element creates a paragraph?", CorrectAnswer = "p", Points = 1, Order = 4 },
                new() { Prompt = "Which CSS property changes text color?", CorrectAnswer = "color", Points = 1, Order = 5 },
                new() { Prompt = "Which CSS property changes the background color?", CorrectAnswer = "background-color", Points = 1, Order = 6 },
                new() { Prompt = "Which HTML attribute specifies an image source?", CorrectAnswer = "src", Points = 1, Order = 7 },
                new() { Prompt = "Which CSS property controls the size of text?", CorrectAnswer = "font-size", Points = 1, Order = 8 },
                new() { Prompt = "Which HTML element creates an unordered list?", CorrectAnswer = "ul", Points = 1, Order = 9 },
                new() { Prompt = "Which CSS selector targets an element by its ID?", CorrectAnswer = "#", Points = 1, Order = 10 }
            }
        };

        context.Users.AddRange(teacher, student);
        context.Courses.AddRange(courseOne, courseTwo, courseThree);
        context.Quizzes.AddRange(mvcQuiz, efQuiz, reactQuiz, htmlQuiz);
        await context.SaveChangesAsync();
    }
}
