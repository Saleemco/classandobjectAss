namespace LibraryApp;

public class LibraryBook
{
    public string Title { get; set; } = string.Empty;
    public bool IsAvailable { get; private set; } = true;

    public void BorrowBook()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            Console.WriteLine($"[SUCCESS] You borrowed ""{Title}""");
        }
        else
        {
            Console.WriteLine($"[FAILED] ""{Title}"" is currently not available");
        }
    }

    public void ReturnBook()
    {
        IsAvailable = true;
        Console.WriteLine($"[RETURNED] You returned ""{Title}"" - Now available");
    }
}
