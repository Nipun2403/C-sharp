using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public int Grade { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "David", Age = 22, Grade = 88 },
            new Student { Name = "Eve", Age = 24, Grade = 75 },
            new Student { Name = "Frank", Age = 21, Grade = 92 },
            new Student { Name = "Grace", Age = 22, Grade = 65 },
            new Student { Name = "Heidi", Age = 25, Grade = 80 }
        };

        Console.Write("Enter minimum grade to filter: ");
        if (!int.TryParse(Console.ReadLine(), out int minGrade))
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        Console.WriteLine("\nChoose sorting option:");
        Console.WriteLine("1. Sort by Name");
        Console.WriteLine("2. Sort by Grade");
        Console.Write("Enter choice: ");
        string choice = Console.ReadLine();

        IEnumerable<Student> filteredStudents;

        if (choice == "1")
        {
            filteredStudents = students
                .Where(student => student.Grade >= minGrade)
                .OrderBy(student => student.Name);
        }
        else if (choice == "2")
        {
            filteredStudents = students
                .Where(student => student.Grade >= minGrade)
                .OrderByDescending(student => student.Grade);
        }
        else
        {
            Console.WriteLine("Invalid choice!");
            return;
        }

        Console.WriteLine("\n--- Filtered Students ---");

        foreach (var student in filteredStudents)
        {
            Console.WriteLine($"{student.Name} | Age: {student.Age} | Grade: {student.Grade}");
        }
    }
}