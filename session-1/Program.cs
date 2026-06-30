// See https://aka.ms/new-console-template for more information
class program {
static void Main(){
Exercise1();
Exercise2();
Exercise3();
Exercise4();
Exercise5();
}



static void Exercise1(){
    Console.WriteLine("____About decimal functionality_____");
    Console.WriteLine();
    decimal grantPerStudentFixed = 1999.99m;

    decimal totalStudentsFixed = 100_000m;

     decimal totalBudgetFixed = grantPerStudentFixed * totalStudentsFixed;


    Console.WriteLine($"Total budget (decimal): {totalBudgetFixed}");
    Console.WriteLine();
    Console.WriteLine();

}

static void Exercise2(){
    Console.WriteLine("____About String Interpolation_____");
    Console.WriteLine();
    string studentName = "Abeba";

int enrollmentCount = 3;
Console.WriteLine($"Student: {studentName}, Courses: {enrollmentCount}");
    Console.WriteLine();
    Console.WriteLine();

}


static void Exercise3(){
    Console.WriteLine("____Null Exception__");
    string name = "Abeba";       // Guaranteed non-null

    string? region = null;        // Explicitly nullable  the '?' is the contract


// Without null check  compiler warning CS8602

// Console.WriteLine(region.ToUpper()); // WARNING: possible null reference


// With null-conditional operator

  Console.WriteLine(region?.ToUpper() ?? "NO REGION ASSIGNED");
    Console.WriteLine();
    Console.WriteLine();
     
}
static void Exercise4(){

    Console.WriteLine("____NUll variable handling____");
string? region = null;

// Safe access with a default

string displayRegion = region ?? "Unassigned";

Console.WriteLine($"Region: {displayRegion}");

// Output: Region: Unassigned

// Null-conditional: call method only if not null

int? length = region?.Length;  // length is null, not a crash

// Practical pattern: Console.ReadLine() returns string?

string? input = Console.ReadLine();

if (input is null)
{
    Console.WriteLine("No input provided.");
    return;
}

// After the null check, 'input' is promoted to non-null string
Console.WriteLine($"You entered: {input.ToUpper()}");
    Console.WriteLine();
    Console.WriteLine();

}

static void Exercise5(){

    Console.WriteLine("=== TMS Core Engine ===");


string studentName = "Kidane";

int courseCount = 5;


Console.WriteLine($"Welcome, {studentName}. You are enrolled in {courseCount} courses.");


// C# 12+ collection expression

string[] courses = ["C# Essentials", "TypeScript", "ASP.NET Core"];

Console.WriteLine($"First course: {courses[0]}");

    Console.WriteLine();
    Console.WriteLine();

}

}