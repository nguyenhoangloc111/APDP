using System;

namespace Lab1._1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var book = new Book("C# in Depth", 49.99m, 10, "Jon Skeet");
            Console.WriteLine(book.ToString());
            //book.OrderCopies(5);
            //book.SellCopy(3);

            var magazine = new Magazine("Tech Monthly", 5.99m, 20, 50, 1);
            Console.WriteLine(magazine.ToString());
            //magazine.AdjustQty(60);
            //magazine.RecNewIssue(2);
            //magazine.SellCopy(10);
        }
    }
}
