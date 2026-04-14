namespace CourseApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Course Registration System ===\n");
        
        Student student = new Student { Name = "Alice" };
        
        Course cs101 = new Course { CourseCode = "CS101", CourseName = "Introduction to Programming" };
        Course math201 = new Course { CourseCode = "MATH201", CourseName = "Calculus II" };
        Course phys101 = new Course { CourseCode = "PHYS101", CourseName = "Physics I" };
        
        student.RegisterCourse(cs101);
        student.RegisterCourse(math201);
        student.RegisterCourse(phys101);
        student.RegisterCourse(cs101);
        
        student.DisplayCourses();
        
        Student student2 = new Student { Name = "Bob" };
        student2.RegisterCourse(cs101);
        student2.RegisterCourse(new Course { CourseCode = "ENG102", CourseName = "English Composition" });
        
        student2.DisplayCourses();
        
        // Test null
        student.RegisterCourse(null);
    }
}
