// See https://aka.ms/new-console-template for more information

using System.Diagnostics;

class Student
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal GPA { get; set; } = 4.0m;
}

class Course
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int CreditHours { get; set; }
    public string Instructor { get; set; }

    public int Capacity { get; set; }
    public int EnrolledCount { get; set; }

    public void EnrollStudent()
    {
        if (EnrolledCount >= Capacity)
        {
            throw new CapacityReachedException(Id);
        }

        EnrolledCount++;

        Console.WriteLine($"Student enrolled successfully in {Name}.");
    }
}

class Enrollment
{
    public string Id { get; set; }
    public Student Student { get; set; }
    public Course Course { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public string Grade { get; set; }
}

public class CapacityReachedException : InvalidOperationException
{
    public string CourseCode { get; }

    public CapacityReachedException(string courseCode)
        : base($"Course '{courseCode}' has reached maximum capacity.")
    {
        CourseCode = courseCode;
    }
}

class EnrollmentService
{
    public async Task<Student> FetchStudentAsync(string studentId)
    {
        Console.WriteLine($"Fetching student {studentId}...");
        await Task.Delay(400);

        return new Student
        {
            Id = studentId,
            Name = $"Student-{studentId}",
            Age = 20,
            GPA = 4.0m
        };
    }

    public async Task<Course> FetchCourseAsync(string courseId)
    {
        Console.WriteLine($"Fetching course {courseId}...");
        await Task.Delay(400);

        return new Course
        {
            Id = courseId,
            Name = $"Course-{courseId}",
            CreditHours = 3,
            Instructor = $"Instructor-{courseId}",
            Capacity = 2,
            EnrolledCount = 0
        };
    }

    public async Task<Enrollment> ProcessEnrollmentAsync(
        Student student,
        Course course)
    {
        await Task.Delay(200);

        course.EnrollStudent();

        return new Enrollment
        {
            Id = $"{student.Id}-{course.Id}",
            Student = student,
            Course = course,
            EnrollmentDate = DateTime.Now,
            Grade = "Not Graded"
        };
    }
}

class Program
{
    // ---------------- Helper Methods ----------------

    static async Task<Student> FetchStudentAsync(string studentId)
    {
        Console.WriteLine($"Fetching student {studentId}...");
        await Task.Delay(400);

        return new Student
        {
            Id = studentId,
            Name = $"Student-{studentId}",
            Age = 22,
            GPA = 4.0m
        };
    }

    static async Task<Course> FetchCourseAsync(string courseId)
    {
        Console.WriteLine($"Fetching course {courseId}...");
        await Task.Delay(400);

        return new Course
        {
            Id = courseId,
            Name = $"Course-{courseId}",
            CreditHours = 3,
            Instructor = $"Instructor-{courseId}"
        };
    }

    static async Task<Enrollment> FetchEnrollmentAsync(
        string studentId,
        string courseId,
        Student student,
        Course course)
    {
        Console.WriteLine($"Fetching enrollment for {studentId} and {courseId}...");
        await Task.Delay(400);

        return new Enrollment
        {
            Id = $"{studentId}-{courseId}",
            Student = student,
            Course = course,
            EnrollmentDate = DateTime.Now,
            Grade = "Not Graded"
        };
    }

    // ---------------- Exercise 1 ----------------

    static async Task Exercise1()
    {
        PrintTitle("EXERCISE 1: Fetching a Single Student");
        var student = await FetchStudentAsync("STU-001");

        Console.WriteLine($"Loaded: {student.Name}\n");
    }

    // ---------------- Exercise 2 ----------------

    static async Task Exercise2()
    {
        PrintTitle("EXERCISE 2: Sequential Student Fetching");
        Console.WriteLine("Sequential:");

        var sw = Stopwatch.StartNew();

        for (int i = 1; i <= 10; i++)
        {
            await FetchStudentAsync($"STU-{i:D3}");
        }

        Console.WriteLine($"Sequential time: {sw.ElapsedMilliseconds}ms\n");
    }

    // ---------------- Exercise 3 ----------------

    static async Task Exercise3()
    {
        PrintTitle("EXERCISE 3: Parallel Student Fetching");
        Console.WriteLine("Parallel:");

        var sw = Stopwatch.StartNew();

        var tasks = Enumerable.Range(1, 10)
            .Select(i => FetchStudentAsync($"STU-{i:D3}"));

        var students = await Task.WhenAll(tasks);

        Console.WriteLine($"Parallel time: {sw.ElapsedMilliseconds}ms\n");
    }

    // ---------------- Exercise 4 ----------------

    static async Task Exercise4()
    {
        PrintTitle("EXERCISE 4: Creating an Enrollment");
        var studentTask = FetchStudentAsync("STU-001");
        var courseTask = FetchCourseAsync("CS101");

        await Task.WhenAll(studentTask, courseTask);

        var enrollment = await FetchEnrollmentAsync(
            "STU-001",
            "CS101",
            studentTask.Result,
            courseTask.Result
        );

        Console.WriteLine(
            $"Enrollment created for {enrollment.Student.Name} in {enrollment.Course.Name}"
        );
    }

    // ---------------- Exercise 5 ----------------

    static async Task<decimal> CalculateScholarshipAsync(string studentId)
    {
        try
        {
            var student = await FetchStudentAsync(studentId);

            if (student.GPA < 2.0m)
            {
                throw new InvalidOperationException(
                    $"Student {student.Name} is not eligible (GPA: {student.GPA}).");
            }

            decimal award = student.GPA >= 3.5m ? 5000m : 2500m;

            return award;
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Eligibility error: {ex.Message}");

            return 0m;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");

            throw;
        }
    }

    static async Task Exercise5()
    {
        PrintTitle("EXERCISE 5: Scholarship Calculation");
        var scholarshipAmount =
            await CalculateScholarshipAsync("STU-001");

        Console.WriteLine(
            $"Scholarship amount: ${scholarshipAmount:F2}");
    }

    // ---------------- Exercise 6 ----------------

    static async Task SendNotificationSafeAsync(Student student)
    {
        try
        {
            await Task.Delay(100);

            Console.WriteLine(
                $"Notification sent to {student.Name}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Notification failed: {ex.Message}");
        }
    }

    static async Task Exercise6()
    {
        PrintTitle("EXERCISE 6: Safe Notification Sending");
        Student student = new Student
        {
            Id = "STU-009",
            Name = "Degefu",
            Age = 60,
            GPA = 4.0m
        };

        await SendNotificationSafeAsync(student);
    }

    // ---------------- Exercise 7 ----------------

    static void Exercise7()
    {
        PrintTitle("EXERCISE 7: Custom Exception Handling");
        Course course = new Course
        {
            Id = "CS101",
            Name = "Introduction to Programming",
            Capacity = 2,
            EnrolledCount = 0
        };

        try
        {
            course.EnrollStudent();
            course.EnrollStudent();
            course.EnrollStudent();
        }
        catch (CapacityReachedException ex)
        {
            Console.WriteLine("Custom Exception Caught!");
            Console.WriteLine(ex.Message);
            Console.WriteLine($"Course Code: {ex.CourseCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    // ---------------- Exercise 8 ----------------

    static async Task Exercise8()
    {
        PrintTitle("EXERCISE 8: Loading Data in Parallel");
        var service = new EnrollmentService();

        var sw = Stopwatch.StartNew();

        var students = await Task.WhenAll(
            service.FetchStudentAsync("STU-001"),
            service.FetchStudentAsync("STU-002"),
            service.FetchStudentAsync("STU-003")
        );

        var courses = await Task.WhenAll(
            service.FetchCourseAsync("CS101"),
            service.FetchCourseAsync("CS102")
        );

        Console.WriteLine(
            $"Loaded in {sw.ElapsedMilliseconds}ms");
    }

    // ---------------- Exercise 9 ----------------

    static async Task Exercise9()
    {
        PrintTitle("EXERCISE 9: Sequential Enrollment Processing");
        var service = new EnrollmentService();

        var students = await Task.WhenAll(
            service.FetchStudentAsync("STU-001"),
            service.FetchStudentAsync("STU-002"),
            service.FetchStudentAsync("STU-003")
        );

        var courses = await Task.WhenAll(
            service.FetchCourseAsync("CS101"),
            service.FetchCourseAsync("CS102")
        );

        foreach (var student in students)
        {
            try
            {
                var record =
                    await service.ProcessEnrollmentAsync(
                        student,
                        courses[0]
                    );

                Console.WriteLine(
                    $"Enrolled: {student.Name} in {courses[0].Name}");
            }
            catch (CapacityReachedException ex)
            {
                Console.WriteLine(
                    $"Failed: {ex.Message}");
            }
        }
    }

    // ---------------- Main ----------------
static void PrintTitle(string title)
{
    Console.WriteLine();
    Console.WriteLine("============================================================");
    Console.WriteLine(title);
    Console.WriteLine("============================================================");
    Console.WriteLine();
}
    static async Task Main()
    {
        await Exercise1();
        await Exercise2();
        await Exercise3();
        await Exercise4();
        await Exercise5();
        await Exercise6();

        Exercise7();

        await Exercise8();
        await Exercise9();
    }
}