namespace Lab1._1
{
    public class Publication
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Copies { get; set; }

        public Publication(string title, decimal price, int copies)
        {
            Title = title;
            Price = price;
            Copies = copies;
        }

        public virtual void SellCopy(int quantity)
        {
            if (quantity <= Copies)
            {
                Copies -= quantity;
                Console.WriteLine($"{quantity} copies sold. Remaining: {Copies}");
            }
            else
            {
                Console.WriteLine("Not enough copies to sell.");
            }
        }
        public override string ToString()
        {
            return Title;
        }
    }
}