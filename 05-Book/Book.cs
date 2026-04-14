namespace BookApp;

public class Book
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public double Price { get; set; }

    public void DisplayBook()
    {
        Console.WriteLine($""{Title}"" by {Author} - ");
    }
}
