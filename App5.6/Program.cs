namespace App5._6;

class Program
{
    static void Main(string[] args)
    {
        while(true)
        {
            Console.Write("Введите пароль: ");
            string password = Console.ReadLine();
            string symbols = "!#;%:?*";
            int digitCount = 0;
            int lowerCount = 0;
            int upperCount = 0;
            int symbolsCount = 0;

            foreach(char c in password)
            {
                if(char.IsDigit(c))
                {
                    digitCount++;
                }
                else if(char.IsLower(c))
                {
                    lowerCount++;
                }
                else if(char.IsUpper(c))
                {
                    upperCount++;
                }
                else if(symbols.Contains(c))
                {
                    symbolsCount++;
                }
            }
            if(password.Length >= 14 && symbolsCount > 0 && digitCount > 0 && lowerCount > 0 && upperCount > 0)
            {
                Console.WriteLine("Введенный пароль правильный и удовлетворяет всем требованиям");
                break;
            }
            else
            {
                Console.WriteLine("Ошибка, пароль не удовлетворяет требованиям");
                continue;
            }
            
        }
        
    }
}
