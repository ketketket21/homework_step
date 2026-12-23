
using System;

namespace homework_1
{
    internal class Program
    {
        static void Main(string[] args)s
        {
            // Davaleba 1

            Console.Write("Sheiyvanet asaki: ");
            int age = int.Parse(Console.ReadLine()!);

            if (age >= 18)
            {
                Console.WriteLine("Xmis micemis ufleba gaqvt");
            }
            else
            {
                Console.WriteLine("Xmis micemis ufleba ar gaqvt");
            }


            // Davaleba 2

            Console.Write("Sheiyvanet pirveli ricxvi: ");
            int a = int.Parse(Console.ReadLine()!);

            Console.Write("Sheiyvanet meore ricxvi: ");
            int b = int.Parse(Console.ReadLine()!);

            Console.Write("Sheiyvanet mesame ricxvi: ");
            int c = int.Parse(Console.ReadLine()!);

            if (a >= b)
            {
                if (a >= c)
                {
                    Console.WriteLine("Pirveli ricxvi maqsimaluria");
                }
                else
                {
                    Console.WriteLine("Mesame ricxvi maqsimaluria");
                }
            }
            else
            {
                if (b >= c)
                {
                    Console.WriteLine("Meore ricxvi maqsimaluria");
                }
                else
                {
                    Console.WriteLine("Mesame ricxvi maqsimaluria");
                }
            }


            // Davaleba 3

            Console.Write("Sheiyvanet pirveli ricxvi: ");
            int x = int.Parse(Console.ReadLine()!);

            Console.Write("Sheiyvanet meore ricxvi: ");
            int y = int.Parse(Console.ReadLine()!);

            if (x == y)
            {
                Console.WriteLine((x + y) * 3);
            }
            else
            {
                Console.WriteLine(x + y);
            }
        }
    }
}
