class Student
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal GPA { get; set; }
}

class Course
{
    public string Id { get; set; }
    public string Title { get; set; }
    public int Capacity { get; set; }
}

class Program
{
    static void Main()
    {
        Exercise1();
        Exercise2();
        Exercise3();
        Exercise4();
        Exercise5();
        Exercise6();
        Exercise7();
    }

    // ==================================================
    // Exercise 1 - Building Collections
    // ==================================================
    static void Exercise1()
    {
        Console.WriteLine("==== Building Collection ====");

        List<string> courseNames =
        [
            "C# Essentials",
            "TypeScript",
            "ASP.NET Core",
            "Angular 21"
        ];

        Dictionary<string, Student> studentInfo = new()
        {
            ["STU-001"] = new() { Name = "Dagmawit", Age = 23 },
            ["STU-002"] = new() { Name = "Abebe", Age = 22 },
            ["STU-003"] = new() { Name = "Kebede", Age = 24 }
        };

        Console.WriteLine($"The first course is {courseNames[0]}");

        var second = studentInfo["STU-002"];

        Console.WriteLine($"Name: {second.Name}, Age: {second.Age}");
    }

    // ==================================================
    // Exercise 2 - Merging Collections
    // ==================================================
    static void Exercise2()
    {
        Console.WriteLine("\n==== Merging Collection ====");

        string[] backendCourses =
        [
            "C# Essentials",
            "ASP.NET Core",
            "EF Core"
        ];

        string[] frontendCourses =
        [
            "TypeScript",
            "Angular 21"
        ];

        // If using C# 12 collection expressions:
        string[] allCourses =
        [
            ..frontendCourses,
            ..backendCourses,
            "Capstone"
        ];

        Console.WriteLine($"The first frontend course is: {allCourses[0]}");
    }

    // ==================================================
    // Exercise 3 - LINQ
    // ==================================================
    static void Exercise3()
    {
        Console.WriteLine("\n==== LINQ ====");

        List<Student> students =
        [
            new() { Id = "S1", Name = "Abeba",  Age = 22, GPA = 3.8m },
            new() { Id = "S2", Name = "Kidane", Age = 25, GPA = 2.9m },
            new() { Id = "S3", Name = "Dawit",  Age = 20, GPA = 3.5m },
            new() { Id = "S4", Name = "Sara",   Age = 23, GPA = 1.8m },
            new() { Id = "S5", Name = "Kidus",  Age = 21, GPA = 3.2m }
        ];

        var honorStudents = students.Where(s => s.GPA >= 3.0m);

        Console.WriteLine(
            $"Students with GPA >= 3.0: {honorStudents.Count()}"
        );

        foreach (var student in students.Where(s => s.GPA >= 3.5m))
        {
            Console.WriteLine($"Honor student: {student.Name}");
        }

        var leaderboard = students
            .OrderByDescending(s => s.GPA)
            .Select(s => new { s.Name, s.GPA });

        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"Name: {entry.Name}, GPA: {entry.GPA}");
        }

        Console.WriteLine(
            $"Average GPA: {students.Average(s => s.GPA)}"
        );

        Console.WriteLine(
            $"Students below 2.0 GPA: {students.Count(s => s.GPA < 2.0m)}"
        );

        Console.WriteLine(
            $"Top student: {students.MaxBy(s => s.GPA)?.Name}"
        );

        Console.WriteLine(
            $"Has probation cases: {students.Any(s => s.GPA < 2.5m)}"
        );
    }

    // ==================================================
    // Exercise 4 - Pattern Matching
    // ==================================================
    static string GetStatus(decimal gpa) => gpa switch
    {
        >= 3.5m => "Honors",
        >= 2.5m => "Good Standing",
        >= 2.0m => "Probation",
        _       => "Academic Warning"
    };

    static void Exercise4()
    {
        Console.WriteLine("\n==== Pattern Matching ====");

        Console.WriteLine(GetStatus(3.5m));
    }

    // ==================================================
    // Exercise 5 - Pyramid of Doom
    // ==================================================
    static void ProcessEnrollment(Student? student, Course? course)
    {
        if (student != null)
        {
            if (course != null)
            {
                if (course.Capacity > 0)
                {
                    Console.WriteLine(
                        $"Enrolling {student.Name} in {course.Title}"
                    );
                }
            }
        }
    }

    static void Exercise5()
    {
        Console.WriteLine("\n==== Pyramid of Doom ====");

        Student student = new()
        {
            Id = "STU-001",
            Name = "Dagmawit",
            Age = 23,
            GPA = 3.8m
        };

        Course course = new()
        {
            Id = "CSC-001",
            Title = "Programming",
            Capacity = 3
        };

        ProcessEnrollment(student, course);
    }

    // ==================================================
    // Exercise 6 - Guard Clauses
    // ==================================================
    static void Process(Student? student, Course? course)
    {
        if (student is null)
            throw new ArgumentNullException(nameof(student));

        if (course is null)
            throw new ArgumentNullException(nameof(course));

        if (course.Capacity <= 0)
            throw new InvalidOperationException(
                $"Course '{course.Title}' is at full capacity."
            );

        Console.WriteLine(
            $"Enrolling {student.Name} in {course.Title}"
        );
    }

    static void Exercise6()
    {
        Console.WriteLine("\n==== Guard Clauses ====");

        Student student = new()
        {
            Id = "STU-001",
            Name = "Dagmawit",
            Age = 23,
            GPA = 3.8m
        };

        Course course = new()
        {
            Id = "CSC-001",
            Title = "Programming",
            Capacity = 3
        };

        Process(student, course);
    }

    // ==================================================
    // Exercise 7 - Grouping Students
    // ==================================================
    static void Exercise7()
    {
        Console.WriteLine("\n==== Grouping Students ====");

        List<Student> students =
        [
            new()
            {
                Id = "STU-001",
                Name = "Dagmawit",
                Age = 23,
                GPA = 3.0m
            },

            new()
            {
                Id = "STU-002",
                Name = "Eyob",
                Age = 23,
                GPA = 3.5m
            },

            new()
            {
                Id = "STU-003",
                Name = "Tsega",
                Age = 22,
                GPA = 3.8m
            }
        ];

        var grouped = students.GroupBy(s => GetStatus(s.GPA));

        foreach (var group in grouped)
        {
            Console.WriteLine(
                $"\n{group.Key}: ({group.Count()} students)"
            );

            foreach (var student in group.OrderByDescending(s => s.GPA))
            {
                Console.WriteLine(
                    $"  {student.Name}: {student.GPA}"
                );
            }
        }
    }
}