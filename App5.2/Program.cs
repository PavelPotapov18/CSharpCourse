namespace App5._2;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите строку: ");
        string data = Console.ReadLine().ToLower();
        string[] dataArray = data.Split(" ");
        string[] reversedArray = new string[dataArray.Length];
        Array.Copy(dataArray, reversedArray, dataArray.Length);
        if(string.Join("", reversedArray) == string.Join("", dataArray))
        {
            Console.WriteLine("Данная строка является палиндромом");
        }
        else
        {
            Console.WriteLine("Данная строка не является палиндромом");
        }
    }
}
