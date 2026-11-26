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
            int[,] shelfCopies = new int[2, 2]
            {
                {3,5 },
                {1,4 },
            };
            Console.WriteLine(shelfCopies[1,0]);
            #endregion
        }
    }
}
