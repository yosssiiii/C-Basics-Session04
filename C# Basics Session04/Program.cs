using System.Runtime.CompilerServices;

namespace C__Basics_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //double[] prices = {25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]); 
            #endregion
            #region question 2
            //int[,] shelfCopies = new int[2, 2]
            //{
            //    {3,5 },
            //    {1,4 },
            //};
            //Console.WriteLine(shelfCopies[1,0]);
            #endregion
            #region question 3
            //PrintWelcomeMessage();
            #endregion
            #region question 4
            //Console.WriteLine(PrintBookTitle("clean code"));
            #endregion
            #region question 5
            //Console.WriteLine(AddBonusPages(400));
            // expect to see 450 because addbonuspages add 50 pages to the input 
            #endregion
            #region question 6
            //double[] prices = { 25.5, 40.0 };
            //Console.WriteLine($"before calling method {prices[0]}");
            //ApplyDiscount(prices);
            //Console.WriteLine($"after calling method {prices[0]}");
            ////expect to see 20.5 because method changes in reference (original value)
            #endregion
            #region question 7
            //int pages = 400;
            //Console.WriteLine($"before calling method {pages}");
            //AddBonusPages(ref pages);
            //Console.WriteLine($"after calling method {pages}");
            #endregion
            #region question 8
            //double[] prices = { 25.5, 40.0 ,30.0 };
            //ReplaceArray(ref prices);
            //foreach (double value in prices)
            //{
            //    Console.WriteLine(value);
            //}
            //Console.WriteLine(prices.Length);
            #endregion
            #region question 9
            //double price;
            //if (TryGetPrice("Clean Code", out price))
            //{
            //    Console.WriteLine(price);
            //}
            #endregion
            #region question 10
            //PrintBookInfo("c# book");
            //PrintBookInfo("C# ", 450);
            #endregion
            #region question 11
            //PrintBookInfo(pages: 450, title: "C# ");
            #endregion
            #region question 12
            PrintAllTitles("first", "second", "third");
            #endregion
        }

        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        public static string PrintBookTitle(string title) // "clean code"
        {
            string sentence = $"Book title : {title}";
            return sentence;
        }
        #region question 5 
        public static int AddBonusPages(int pages)
        {
            int afterward = pages + 50;
            return afterward;
        }
        #endregion
        #region question 6
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        #endregion
        #region question 7 
        public static void AddBonusPages(ref int pages)
        {
            pages = pages + 50;  // can be written : pages += 50;
            
        }
        #endregion
        #region question 8
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };


        }
        #endregion
        #region question 9
        public static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }else
            {
                price = 0;
                return false;
            }
        }
        #endregion
        #region question 10
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }
        #endregion
        #region question 11
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
                Console.WriteLine(title);
        }
        #endregion

    }
}
