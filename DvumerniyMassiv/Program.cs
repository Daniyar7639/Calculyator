namespace DvumerniyMassiv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] myArray;
            myArray = new int[5,4];
            Random random = new Random();
            int height = myArray.GetLength(0);
            int width = myArray.GetLength(1);
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    myArray[i, j] = random.Next(100);
                }
            }
             
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Console.Write(myArray[y, x] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
