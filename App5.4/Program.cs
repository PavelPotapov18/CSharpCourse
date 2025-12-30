using System.Text;

namespace App5._4;

class Program
{
    static void Main(string[] args)
    {
        StringBuilder data = new StringBuilder();
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();
        data.Append($"Имя: {name}, ");

        Console.Write("Введите возраст: ");
        string age = Console.ReadLine();
        data.Append($"Возраст: {age}, ");

        Console.Write("Введите город: ");
        string city = Console.ReadLine();
        data.Append($"Город: {city}");

        Console.WriteLine(data.ToString());
    }
}
