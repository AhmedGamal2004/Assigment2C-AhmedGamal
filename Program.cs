using System;

namespace Assignment2;

class Program
{
    static void Main(string[] args)
    {
        // 1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        // 2
        int[,] shelfCopies = {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine(shelfCopies[1, 0]);

        // 3
        PrintWelcomeMessage();

        // 4
        PrintBookTitle("Clean Code");

        // 5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);

        // 6
        prices = new double[] { 25.5, 40.0 };
        ApplyDiscount(prices);
        Console.WriteLine(prices[0]);

        // 7
        pages = 400;
        AddBonusPagesByRef(ref pages);
        Console.WriteLine(pages);

        // 8
        ReplaceArray(ref prices);
        Console.WriteLine(prices.Length);

        // 9
        PrintBookInfo("Clean Code");
        PrintBookInfo("Refactoring", 450);

        // 10
        PrintBookInfo(pages: 250, title: "The Pragmatic Programmer");
    }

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
        Console.WriteLine(title + " - " + pages + " pages");
    }
}
