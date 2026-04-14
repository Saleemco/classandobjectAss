namespace GradeApp;

public class Student
{
    public string Name { get; set; } = string.Empty;
    public List<double> Scores { get; set; } = new List<double>();

    public double CalculateAverage()
    {
        if (Scores == null || Scores.Count == 0)
        {
            return 0;
        }
        return Scores.Average();
    }

    public string GetGrade()
    {
        double avg = CalculateAverage();
        if (avg >= 90) return "A";
        if (avg >= 80) return "B";
        if (avg >= 70) return "C";
        if (avg >= 60) return "D";
        return "F";
    }
}
