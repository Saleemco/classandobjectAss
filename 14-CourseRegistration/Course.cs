namespace CourseApp;

public class Course
{
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;

    public void DisplayInfo()
    {
        Console.WriteLine($"  [{CourseCode}] {CourseName}");
    }
}
