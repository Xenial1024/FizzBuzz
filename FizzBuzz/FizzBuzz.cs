using System;

namespace FizzBuzz
{
    public class FizzBuzz
    {
        public static string Play(int liczba) =>
            liczba % 15 == 0 ? "FizzBuzz" :
            liczba % 3 == 0 ? "Fizz" :
            liczba % 5 == 0 ? "Buzz" :
            liczba.ToString();
    }
}
