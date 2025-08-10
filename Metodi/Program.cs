namespace Metodi
{
    internal class Program
    {
        /*static void PrintLine(string symbol, uint symbolsCount) 
        {
            for (int i = 0; i < symbolsCount; i++)
            {
                Console.Write(symbol);
            }
        }*/
        static int[] GetArr()
        {
            int[] myArr = { 1, 2, 3 };
            return myArr;
        }
        static void Main(string[] args)
        {
            int[] myArrr = GetArr();
            Console.WriteLine("Сумма элементов массива " + (myArrr?.Sum() ?? 0));

            /*Console.WriteLine("Vvedite symbol");
            string symbol = Console.ReadLine();
            Console.WriteLine("Vvedite kolichestvo symbola");
            uint symbolsCount = uint.Parse(Console.ReadLine());

            PrintLine(symbol, symbolsCount);*/
            
        }
    }
}
