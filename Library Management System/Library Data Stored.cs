public static class LibraryDataStore
{
    public static List<Book> Books { get; set; } = new List<Book>
    {
        new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0743273565" },
        new Book { Id = 2, Title = "1984", Author = "George Orwell", ISBN = "978-0451524935" },
        new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "978-0061120084" }
    };

    public static List<Member> Members { get; set; } = new List<Member>
    {
        new Member { Id = 1, Name = "Alice Smith", Email = "alice@example.com" },
        new Member { Id = 2, Name = "Bob Johnson", Email = "bob@example.com" }
    };

    public static List<Loan> Loans { get; set; } = new List<Loan>();

    public static int GetNextBookId() => Books.Any() ? Books.Max(b => b.Id) + 1 : 1;
    public static int GetNextMemberId() => Members.Any() ? Members.Max(m => m.Id) + 1 : 1;
    public static int GetNextLoanId() => Loans.Any() ? Loans.Max(l => l.Id) + 1 : 1;
}