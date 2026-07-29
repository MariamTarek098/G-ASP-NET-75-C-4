using System.Reflection.Metadata.Ecma335;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 1
            Fun01();
            // Question 2
            Fun02();
            // Question 3
            PrintWelcomeMessage();
            // Question 4
            PrintBookTitle("Clean Code");

            // Question 5
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine($"Pages after AddBonusPages: {pages}");

            // Question 6
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine($"Prices after ApplyDiscount: {prices[0]}");

            // Question 7
            AddBonusPagesByRef(ref pages);
            Console.WriteLine($"Pages after AddBonusPagesByRef: {pages}");

            // Question 8
            ReplaceArray(ref prices);
            Console.WriteLine($"Length: {prices.Length}" );

            // Question 9
            bool found = TryGetPrice("Clean Code", out double price);

            if (found)
            { 
                Console.WriteLine($"Try: {found} {price}");          
            }

            // Question 10
            PrintBookInfo("Clean Code");
            PrintBookInfo("Clean Code", 20);


            // Question 11
            PrintBookInfo(pages: 500, title: "Clean Code");

            // Question 12
            PrintAllTitles(
                "Clean Code",
                "The Pragmatic Programmer",
                "Refactoring"
            );
        }



        // Question 1
        static void Fun01(){

            double[] prices = [25.5, 40.0, 33.75];

            Console.WriteLine(prices[1]);
            Console.WriteLine();
        }

        // Question 2
        static void Fun02()
        {
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1,0]);
            Console.WriteLine();
        }

        // Question 3
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
            Console.WriteLine();
        }

        // Question 4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
            Console.WriteLine();

        }


        // Question 5
        static void AddBonusPages(int pages)
        {
            pages += 50;
            Console.WriteLine();
            //  This change will not affect the original variable in Main because integers are passed by value not by reference.
            //  The original variable in Main remains unchanged.
        }


        // Question 6
        static void ApplyDiscount(double[] prices)
        {
            prices[0]= prices[0] - 5.0;
            Console.WriteLine();
            // This change will affect the original array in Main because arrays are reference types.
        }

        // Question 7
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
            Console.WriteLine();
            // This change will affect the original variable in Main because it is passed by reference using the ref.
        }


        // Question 8
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
            Console.WriteLine();
        }


        // Question 9
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;

            }
            else
            {
                price = 0.0;
                return false;
            }

        }


        // Question 10
        static void PrintBookInfo(string title, int pages = 300)
        { 
            Console.WriteLine($"Book title: {title}, Pages: {pages}");
            Console.WriteLine();
        }



        // Question 12
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }

        }



        }
}