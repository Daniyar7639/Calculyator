// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
// Способы инициализации массива:
//int[] myArray = new int[5];
//int[] myArray = new int[5] {2,3,4,5,6,};
//int[] myArray = new int[] { 2, 3, 4, 5, 6, 7};
//int[] myArray = new [] { 2, 3, 4, 5, 6, 7 };
//int[] myArray =  { 2, 3, 4, 5, 6, 7, 1 };
//int[] myArray = Enumerable.Range(2, 4).ToArray(); //от 2 до 4 элемента
/*int sum = 0;
int sum2 = 0;
foreach (int i in myArray)
{
    if (i%2==0)
    {
        
        sum += i;
        
    }
    else
    {
        sum2 += i;
    }
    
    //Console.WriteLine(i);
}int min = Math.Min(myArray);

Console.WriteLine("Сумма четних: " + sum);
Console.WriteLine("Сумма нечетних: " + sum2);*/
Console.Write("Количество элементов в масссиве ");
int arr = int.Parse(Console.ReadLine());
int[] myArray = new int[arr];
for (int i =0; i < arr; i++)
{
    Console.Write("\n Введите элемент массива под индексоим {i}: \t");
    myArray[i] = int.Parse(Console.ReadLine());
}
int minValue = myArray[0];
for (int i = 1; i < myArray.Length; i++)
{
    if (myArray[i] < minValue)
    {
        minValue = myArray[i];
    }
}

Console.WriteLine($" \n Minimal Value: \t {minValue}");
Console.WriteLine(" \n количество элементов в массиве: " + myArray.Length);
Console.WriteLine(" \n Вывод элементов массива: ");
for (int i = 0; i < myArray.Length; i++)
{
    Console.WriteLine(myArray[i]);
}