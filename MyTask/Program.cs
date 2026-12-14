/*class Program
{
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Title: {title}, Pages: {pages}");
    }

    static void Main()
    {
        //Q1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        //Q2
        int[,] shelfCopies = new int[2, 2]
        {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine(shelfCopies[1, 0]);

        //Q3
        PrintWelcomeMessage();

        //Q4
        PrintBookTitle("Clean Code");

        //Q5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);

        //Q6
        double[] discountPrices = { 25.5, 40.0 };
        ApplyDiscount(discountPrices);
        Console.WriteLine(discountPrices[0]);

        //Q7
        AddBonusPagesByRef(ref pages);
        Console.WriteLine(pages);

        //Q8
        ReplaceArray(ref discountPrices);
        Console.WriteLine(discountPrices.Length);

        //Q9
        PrintBookInfo("Clean Code");
        PrintBookInfo("Design Patterns", 395);

        //Q10
        PrintBookInfo(pages: 450, title: "Refactoring");
    }
}
/*