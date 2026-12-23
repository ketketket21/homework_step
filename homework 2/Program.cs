using System;

using System;

namespace homework_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Davaleba 1: Gamravlebis tabula
            Console.WriteLine("--- Davaleba 1 ---");
            Console.Write("Sheiyvanet ricxvi: ");
            int number = int.Parse(Console.ReadLine()!);

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} * {i} = {number * i}");
            }

            // Davaleba 2: Luwi ricxvebis jami
            Console.WriteLine("\n--- Davaleba 2 ---");
            Console.Write("Sheiyvanet ricxvi: ");
            int limit = int.Parse(Console.ReadLine()!);
            int sum = 0;

            for (int i = 1; i <= limit; i++)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
            }
            Console.WriteLine($"Luwi ricxvebis jami {limit}-mde aris: {sum}");

            // Davaleba 3: Randomuli ricxvis gamocnoba
            Console.WriteLine("\n--- Davaleba 3 ---");
            Random random = new Random();
            int secretNumber = random.Next(1, 101);
            int userGuess = 0;

            Console.WriteLine("Gamoicani ricxvi 1-dan 100-mde!");

            while (userGuess != secretNumber)
            {
                Console.Write("Sheiyvanet tqveni varianti: ");
                userGuess = int.Parse(Console.ReadLine()!);

                if (userGuess < secretNumber)
                {
                    Console.WriteLine("Chafiqrebuli ricxvi metia.");
                }
                else if (userGuess > secretNumber)
                {
                    Console.WriteLine("Chafiqrebuli ricxvi naklebia.");
                }
                else
                {
                    Console.WriteLine("Gilocav! Sworad gamoicani!");
                }
            }
        }
    }
}