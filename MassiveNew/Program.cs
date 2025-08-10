
namespace MassiveNew
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] myArray = { 4, 8, 23, 12, 5 };
            //Console.WriteLine(Array.Find(myArray, i => i > 5 ));

            //Index myIndex = new Index(3, true);
            // Range myRange = 1..3;
            //Range myRange = new Range(1,4); //1..4
            //int [] myArray2 = myArray[myRange];

            //int[] myArray2 = myArray(myIndex);\
            //Console.WriteLine(myArray[myIndex]);

            int[,] myArray;
            myArray = new int[,] 
            {
                {1, 2, 3, 4, 5 },
                {1, 2, 3, 4, 5 },
                {1, 2, 3, 4, 5 }
            };
            int height = myArray.GetLength(0);
            int width = myArray.GetLength(1);
            for (int y = 0; y < height; y++) 
            {
                for (int x = 0; x < width; x++) { 
                    Console.Write(myArray[y, x] + "\t");
                }
                Console.WriteLine();
            }

            
        }
        
    }
}
