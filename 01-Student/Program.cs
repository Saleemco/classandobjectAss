namespace StudentApp;

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student { Id = 1, Name = "Alice", Age = 20 };
        Student s2 = new Student { Id = 2, Name = "Bob", Age = 22 };
        Student s3 = new Student { Id = 3, Name = "Charlie", Age = 21 };

        Console.WriteLine("=== Student Information ===");
        s1.DisplayInfo();
        s2.DisplayInfo();
        s3.DisplayInfo();
    }
}
