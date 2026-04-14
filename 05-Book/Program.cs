namespace BookApp;

class Program
{
    static void Main(string[] args)
    {
        List<Book> books = new List<Book>
        {
            new Book { Title = "C# Fundamentals", Author = "John Doe", Price = 29.99 },
            new Book { Title = "OOP Principles", Author = "Jane Smith", Price = 34.99 },
            new Book { Title = "Clean Code", Author = "Robert Martin", Price = 42.50 },
            new Book { Title = "Design Patterns", Author = "Gang of Four", Price = 55.00 }
        };

        Console.WriteLine("=== Mini Book List ===");
        foreach (var book in books)
        {
            book.DisplayBook();
        }
        Console.WriteLine($"\nTotal Books: {books.Count}");
    }
}
