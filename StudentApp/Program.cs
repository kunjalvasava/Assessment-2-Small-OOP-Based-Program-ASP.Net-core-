using System;
using System.Collections.Generic;
using System.Linq;
using StudentApp.Models;

class Program
{
    static void Main(string[] args)
    {
        // 4. Create multiple student objects
        List<Student> students = new List<Student>
        {
            new Student(101, "Alice", "CS", 2024, 85),
            new Student(102, "Bob", "IT", 2023, 70),
            new Student(103, "Charlie", "CS", 2024, 92),
            new Student(104, "David", "ECE", 2022, 65),
            new Student(105, "Eve", "IT", 2024, 88)
        };

        // 5. Display all student records
        Console.WriteLine("--- All Student Records ---");
        students.ForEach(s => Console.WriteLine(s));

        // 6. Find students with marks > 75
        Console.WriteLine("\n--- Students with Marks > 75 ---");
        var highScorers = students.Where(s => s.Marks > 75);
        foreach (var s in highScorers) Console.WriteLine(s);

        // 7. Sort students by marks (Descending)
        var sortedStudents = students.OrderByDescending(s => s.Marks).ToList();

        // 8. Display top 3 scorers
        Console.WriteLine("\n--- Top 3 Scorers ---");
        var top3 = sortedStudents.Take(3);
        foreach (var s in top3) Console.WriteLine(s);
    }
}