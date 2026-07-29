class Book : AbstractBook, IBorrowable
{
    public void Borrow()
    {
        Console.WriteLine("Book borrowed");
    }

    public void ReturnBook()
    {
        Console.WriteLine("Book returned");
    }
}