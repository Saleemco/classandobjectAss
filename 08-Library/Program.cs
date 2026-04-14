namespace LibraryApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Library System Simulation ===");
        
        LibraryBook book = new LibraryBook { Title = "The Great Gatsby" };
        
        Console.WriteLine($"\nBook: {book.Title}\n");
        
        book.BorrowBook();
        book.BorrowBook();
        book.ReturnBook();
        book.BorrowBook();
        book.ReturnBook();
    }
}
