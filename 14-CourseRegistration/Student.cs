namespace CourseApp;

public class Student
{
    public string Name { get; set; } = string.Empty;
    public List<Course> Courses { get; set; } = new List<Course>();

    public void RegisterCourse(Course course)
    {
        if (course == null)
        {
            Console.WriteLine("[ERROR] Cannot register null course");
            return;
        }
        
        if (string.IsNullOrEmpty(course.CourseCode))
        {
            Console.WriteLine("[ERROR] Course code cannot be empty");
            return;
        }
        
        if (!Courses.Any(c => c.CourseCode == course.CourseCode))
        {
            Courses.Add(course);
            Console.WriteLine($"[REGISTERED] {Name} -> {course.CourseName} ({course.CourseCode})");
        }
        else
        {
            Console.WriteLine($"[ALREADY REGISTERED] {Name} is already in {course.CourseCode}");
        }
    }

    public void DisplayCourses()
    {
        Console.WriteLine($"\n========== {Name}'s Courses ==========");
        if (Courses.Count == 0)
        {
            Console.WriteLine("No courses registered");
        }
        else
        {
            foreach (var c in Courses)
            {
                c.DisplayInfo();
            }
            Console.WriteLine($"Total: {Courses.Count} course(s)");
        }
        Console.WriteLine("=====================================\n");
    }
}
