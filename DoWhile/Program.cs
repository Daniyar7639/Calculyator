namespace DoWhile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter start value");
            int startValue =int.Parse(Console.ReadLine());
            Console.WriteLine("Enter limit value");
            int limitValue = int.Parse(Console.ReadLine());

            uint oddNumbersSum = 0;
            uint evenNumbersSum = 0;
            int summOfOddnumbers = 0;
            int summOfEvenNumbers = 0;

            
            do
            {
                if (startValue % 2 ==0)
                {
                    
                    oddNumbersSum++;
                    summOfOddnumbers += startValue;
                    
                }
                else 
                {
                    evenNumbersSum++;
                    summOfEvenNumbers += startValue;
                }
                startValue++;
            }
            while (startValue <= limitValue);
            Console.WriteLine("Количества четных чисел: " + oddNumbersSum);
            Console.WriteLine("Количества не четных чисел: " + evenNumbersSum);
            Console.WriteLine("Сумма четных чисел: " + summOfOddnumbers);
            Console.WriteLine("Сумма не четных чисел: " + summOfEvenNumbers);

            Console.ReadKey();


        }
    }
}
