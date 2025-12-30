using System.Text;

namespace App5._1;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ввеедите строку: ");
        string[] data = Console.ReadLine().Split(' ');
        int maxLength = 0;
        string maxString = "";
        foreach (string s in data)
        {
            if (s.Length > maxLength)
            {
                maxLength = s.Length;
                maxString = s;
            }
        }
        Console.Write($"Самое длинное слово - {maxString}, его длина - {maxLength} символов");
    }
}
