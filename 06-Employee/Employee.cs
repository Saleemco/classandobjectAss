namespace EmployeeApp;

public class Employee
{
    public string Name { get; set; } = string.Empty;
    public double Salary { get; set; }

    public double CalculateAnnualSalary()
    {
        return Salary * 12;
    }
}
