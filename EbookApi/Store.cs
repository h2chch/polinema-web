namespace EbookApi;

// In-memory data store registered as a singleton; lost on restart.
public class Store
{
    public object Lock { get; } = new();
    public List<User> Users { get; } = [];
    public List<Loan> Loans { get; } = [];
    public List<Book> Books { get; } =
    [
        new() { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Description = "A handbook of agile software craftsmanship.", TotalCopies = 3, AvailableCopies = 3 },
        new() { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Description = "Your journey to mastery.", TotalCopies = 2, AvailableCopies = 2 },
        new() { Id = 3, Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", Description = "A comprehensive algorithms textbook.", TotalCopies = 1, AvailableCopies = 1 },
        new() { Id = 4, Title = "Design Patterns", Author = "Erich Gamma", Description = "Elements of reusable object-oriented software.", TotalCopies = 2, AvailableCopies = 2 },
    ];

    public int NextUserId() => Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;
    public int NextLoanId() => Loans.Count == 0 ? 1 : Loans.Max(l => l.Id) + 1;
}
