using System.Linq.Expressions;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                //Calculyator.........................................................!:
                double a, b, result;
                string action;
                try
                {
                    Console.WriteLine("Enter the first a number");
                    a = double.Parse(Console.ReadLine());

                    Console.WriteLine("Enter a the second number");
                    b = double.Parse(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid Enter");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("Enter a  operation: '+', '-', '*', '/' ");
                action = Console.ReadLine();

                if (action == "+")
                {
                    result = a + b;
                    Console.WriteLine(a + "+" + b + "=" + result);
                }
                else if (action == "-")
                {
                    result = a - b;
                    Console.WriteLine(a + "-" + b + "=" + result);
                }
                else if (action == "*")
                {
                    result = a * b;
                    Console.WriteLine(a + "*" + b + "=" + result);
                }
                else if (action == "/")
                {
                    if (b == 0)
                    {
                        Console.WriteLine(a + "*" + b + "=" + 0);
                    }
                    else
                    {
                        result = a / b;
                        Console.WriteLine(a + "/" + b + "=" + result);
                    }

                }
                else
                {
                    Console.WriteLine("Нет такого оператора в списке");
                }

                Console.ReadKey();
            }
        }
    }
}
