namespace App5._3;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Месяц: ");
        string month = Console.ReadLine();

        Console.Write("Год: ");
        string year = Console.ReadLine();

        Console.Write("Общая сумма продаж: ");
        double salesSum = double.Parse(Console.ReadLine());

        Console.Write("Количество проданных товаров: ");
        int salesCount = int.Parse(Console.ReadLine());


        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Отчёт о продажах за {month} {year}");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Общая сумма продаж: {0:N2} р.", salesSum);
        Console.WriteLine("Количество проданных товаров: {0:N0} шт.", salesCount);
        Console.WriteLine("Средняя стоимость товара: {0:N2} р.", salesSum / salesCount);
        Console.WriteLine("--------------------------------");
    }
}
з