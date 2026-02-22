namespace StudentApp.Models
{
    public class Student
    {
        // Encapsulation: Private fields with Public properties (get/set)
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public int Year { get; set; }
        public int Marks { get; set; }

        // Constructor to initialize values
        public Student(int id, string name, string dept, int year, int marks)
        {
            StudentId = id;
            Name = name;
            Department = dept;
            Year = year;
            Marks = marks;
        }

        public override string ToString()
        {
            return $"ID: {StudentId} | Name: {Name} | Dept: {Department} | Year: {Year} | Marks: {Marks}";
        }
    }
}