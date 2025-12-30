using System.Text.RegularExpressions;

namespace App5._5;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите номер: ");
        string number  = Console.ReadLine();

        string format = @"\+7\(\d{3}\)\d{3}-\d{2}-\d{2}";

        if(Regex.IsMatch(number, format, RegexOptions.IgnoreCase))
        {
            Console.WriteLine("Введенный номер соответствует заданому формату");
        }
        else
        {
            Console.WriteLine("Введенный номер не соответствует заданому формату");
        }
    }
}
