namespace GradeApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Student Grade System ===\n");
        
        Student student = new Student { Name = "Emma" };
        student.Scores.AddRange(new[] { 85.0, 92.0, 78.0, 88.0 });
        
        DisplayStudentInfo(student);
        
        Student student2 = new Student { Name = "James" };
        student2.Scores.AddRange(new[] { 95.0, 88.0, 91.0, 94.0 });
        DisplayStudentInfo(student2);
        
        Student student3 = new Student { Name = "Tom" };
        student3.Scores.AddRange(new[] { 55.0, 60.0, 45.0, 58.0 });
        DisplayStudentInfo(student3);
        
        // Test empty scores
        Student student4 = new Student { Name = "New Student" };
        DisplayStudentInfo(student4);
    }
    
    static void DisplayStudentInfo(Student s)
    {
        Console.WriteLine($"Student: {s.Name}");
        Console.WriteLine($"Scores: {string.Join(", ", s.Scores)}");
        Console.WriteLine($"Average: {s.CalculateAverage():F2}");
        Console.WriteLine($"Grade: {s.GetGrade()}");
        Console.WriteLine();
    }
}
