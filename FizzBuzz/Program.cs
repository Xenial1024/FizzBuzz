using System;

namespace FizzBuzz
{
    internal class Program : FizzBuzz
    {
        static void Main()
        {
            while (true)
            {
                Console.Write("Wpisz liczbę całkowitą: ");

                if (int.TryParse(Console.ReadLine(), out int liczba))
                    Console.WriteLine(FizzBuzz.Play(liczba));
                else
                    Console.WriteLine("Wprowadzono błędną wartość lub nie wprowadzono jej wcale.");
            }
        }
    }
}
