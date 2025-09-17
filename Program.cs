namespace Lab1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Book book = new Book("C# Programming", 29.99m, 10, "John Doe");
            book.SellCopy();
            book.OrderCopies(5);
            Console.WriteLine(book.ToString());//Programming by John Doe

            Magazine magazine = new Magazine("Tech Monthly", 5.99m, 20, 15, 42);
            magazine.SellCopy();
            magazine.AdjustQty(10);
            magazine.RecNewIssue();
            Console.WriteLine(magazine.ToString()); //Tech Monthly (42)

        }
    }
}
