namespace EmployeeApp;

class Program
{
    static void Main(string[] args)
    {
        Employee emp = new Employee { Name = "John Wilson", Salary = 5000 };
        
        Console.WriteLine("=== Employee Salary System ===");
        Console.WriteLine($"Employee: {emp.Name}");
        Console.WriteLine($"Monthly Salary: ");
        Console.WriteLine($"Yearly Salary: ");
    }
}
