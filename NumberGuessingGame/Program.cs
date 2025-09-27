using System.Text;

namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] _)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Random random = new();
            bool playAgain = true;
            while (playAgain)
            {
                int number = random.Next(1, 101);
                int userGuess = 0;
                int attempts = 0;
                Console.WriteLine("Toi da chon 1 so tu 1 - 100");
                Console.WriteLine("Moi ban doan");
                while (userGuess != number)
                {
                    attempts++;
                    Console.Write("Nhap so cua ban: ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out userGuess))
                    {
                        if (userGuess < number)
                        {
                            Console.WriteLine("So ban doan nho hon so da chon");
                        }
                        else if (userGuess > number)
                        {
                            Console.WriteLine("So ban doan lon hon so da chon");
                        }
                        else
                        {
                            Console.WriteLine($"Chuc mung! Ban da doan dung so {number} trong {attempts} lan thu.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Vui long nhap mot so hop le.");
                    }
                }
                Console.Write("Ban co muon choi lai khong? (y/n): ");
                string? playAgainInput = Console.ReadLine();
                playAgain = playAgainInput?.Equals("y", StringComparison.OrdinalIgnoreCase) ?? false;

                Console.WriteLine("-----------------------------");

            }

        }
    }
}
