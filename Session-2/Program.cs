// See https://aka.ms/new-console-template for more information
class Student{
    public string Id {set; get;}
    public string Name {set; get;}
    public int Age {set; get;}
    public decimal GPA {get; set;}
}

class Course{
    public string Id {set; get;}
    public string Title {set; get;}
    public int Capacity {set; get;}
    
    
}
class Program{
    static void Main(){
        Exercise1();
        Exercise2();
        Exercise3();
        Exercise4();
        Exercise5();
        Exercise6();
        Exercise7();


    }
    static void Exercise1(){
    List<string> courseName=["C# Essentials", "TypeScript", "ASP.NET Core", "Angular 21"];
        Dictionary<string, Student> studentInfo= new(){
            ["STU-001"]=new(){
                Name="Dagmawit",
                Age=23
            },
            ["STU-002"]=new(){
                Name="Abebe",
                Age=22
            },
            ["STU-003"]=new(){
                Name="Kebede",
                Age=24
            }
        };
        Console.WriteLine("====Building Collection=====");
        Console.WriteLine($"The first course is {courseName[0]}");

        var second=studentInfo["STU-002"];
    
        Console.WriteLine($"Name :{second.Name}, Age :{second.Age}");
    }
    static void Exercise2(){
        Console.WriteLine();
        Console.WriteLine("====Merging Collection====");

        string[] backendCourses=["C# Essentials", "ASP.NET Core", "EF Core"];
        string[] frontendCourses=["TypeScript", "Angular 21"];
        string[] AllCourses=["..frontendCourses", "..backendCourses", "capstone"];
        Console.WriteLine($"The frontend courses are :{AllCourses[0]}");
        Console.WriteLine();
    }
    static void Exercise3(){
        Console.WriteLine();
        Console.WriteLine("====LINQ====");

    List<Student> student=[
        new() { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },

    new() { Id = "S2", Name = "Kidane", Age = 25, GPA = 2.9m },

    new() { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.5m },

    new() { Id = "S4", Name = "Sara",  Age = 23, GPA = 1.8m },

    new() { Id = "S5", Name = "Kidus", Age = 21, GPA = 3.2m },

    ]; 

    var HonorStudent= student.Where(s=>s.GPA>=3.0m);
    Console.WriteLine($"The number of studets whose gpa is >3.0 is :{HonorStudent.Count()}"); 

    var Honor= student.Where(s=>s.GPA>=3.5m);     
  
  foreach(var honor in Honor){
    Console.WriteLine($"The name is the students who got more than 3.0 GPA :{honor.Name}");
  }

    
    
    var leaderBoard= student.OrderByDescending(s=>s.GPA)
                     .Select(s=>new {s.Name, s.GPA});
    
  

    foreach(var entry in leaderBoard){
        Console.WriteLine($"Name :{entry.Name} , GPA: {entry.GPA}");
    }

   var studentAvg= student.Average(s=>s.GPA);
    Console.WriteLine($"The average of the total GPA is :{studentAvg}");

    var studeless= student.Count(s=>s.GPA<2.0m);
    Console.WriteLine($"Student who got less than two GPA: {studeless}");

    var TopStudent= student.MaxBy(s=>s.GPA);
    Console.WriteLine($"The top student is :{TopStudent.Name}");

    var  hasProhabition=student.Any(s=>s.GPA<2.5m);
    Console.WriteLine($"Has probation cases:{hasProhabition}");

} 
static string GetStatus(decimal gpa) => gpa switch{

    >= 3.5m => "Honors",

    >= 2.5m => "Good Standing",

    >= 2.0m => "Probation",

    _       => "Academic Warning"

};

static void Exercise4(){
    Console.WriteLine();
    Console.WriteLine("====Pattern matching====");
    string status = GetStatus(3.5m);
    Console.WriteLine(status);

}
static void ProcessEnrollment(Student? student, Course? course)
{

    if (student != null)
    {

        if (course != null)
        {

            if (course.Capacity > 0)
            {

                // Finally, the actual logic  buried 3 levels deep

                Console.WriteLine($"Enrolling {student.Name} in {course.Title}");

            }
        }
    }
}

static void Exercise5(){
    Console.WriteLine();
    Console.WriteLine("====pyramid of doom====");
    Student s = new Student
{
    Id = "STU-001",
    Name = "Dagmawit",
    Age = 23,
    GPA = 3.8m

};
    Course c= new Course{
    Id="Csc-001",
    Title="programming",
    Capacity=3
    };
ProcessEnrollment(s,c);

}
static  void Process(Student? student, Course? course)
{

    if (student is null)

        throw new ArgumentNullException(nameof(student));


    if (course is null)

        throw new ArgumentNullException(nameof(course));


    if (course.Capacity <= 0)

        throw new InvalidOperationException($"Course '{course.Title}' is at full capacity.");


    // Happy path  clean and flat

    Console.WriteLine($"Enrolling {student.Name} in {course.Title}");

}


static void Exercise6(){
Console.WriteLine();
    Console.WriteLine("====guard clauses====");
    Student s = new Student
{
    Id = "STU-001",
    Name = "Dagmawit",
    Age = 23,
    GPA = 3.8m

};
    Course c= new Course{
    Id="Csc-001",
    Title="programming",
    Capacity=3
    };
Process(s,c);    

}

static void Exercise7(){
List<Student> students=[
    new(){
        Id = "STU-001",
    Name = "Dagmawit",
    Age = 23,
    GPA = 3.0m

    },
    new(){
        Id = "STU-001",
    Name = "Eyob",
    Age = 23,
    GPA = 3.5m

    },
    new(){
        Id = "STU-001",
    Name = "Tsega",
    Age = 22,
    GPA = 3.8m

    }

];

var grouped = students

    .GroupBy(s => s.GPA switch

    {

        >= 3.5m => "Honors",

        >= 2.5m => "Good Standing",

        >= 2.0m => "Probation",

        _       => "Academic Warning"

    });


foreach (var group in grouped)
{

    Console.WriteLine($"\n{group.Key}: ({group.Count()} students)");

    foreach (var student in group.OrderByDescending(s => s.GPA))

        Console.WriteLine($"  {student.Name}: {student.GPA}");

}

}
}
