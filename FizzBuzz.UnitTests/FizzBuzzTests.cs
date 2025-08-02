using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FizzBuzz.UnitTests
{
    public class FizzBuzzTests
    {
        [Test]
        public void Play_WhenInputIsDivisibleOnlyBy3_ShouldReturnFizz()
        {
            // Arrange
            int input = 3;
            string expected = "Fizz";
            // Act
            string result = FizzBuzz.Play(input);
            // Assert
            ClassicAssert.AreEqual(expected, result);
        }
        [Test]
        public void Play_WhenInputIsDivisibleOnlyBy5_ShouldReturnBuzz()
        {
            // Arrange
            int input = 5;
            string expected = "Buzz";
            // Act
            string result = FizzBuzz.Play(input);
            // Assert
            ClassicAssert.AreEqual(expected, result);
        }
        [Test]
        public void Play_WhenInputIsDivisibleOnlyBy15_ShouldReturnFizzBuzz()
        {
            // Arrange
            int input = 15;
            string expected = "FizzBuzz";
            // Act
            string result = FizzBuzz.Play(input);
            // Assert
            ClassicAssert.AreEqual(expected, result);
        }
        [Test]
        public void Play_WhenInputIsNotDivisibleBy3Or5_ShouldReturnInput()
        {
            // Arrange
            int input = 1;
            string expected = "1";
            // Act
            string result = FizzBuzz.Play(input);
            // Assert
            ClassicAssert.AreEqual(expected, result);
        }
    }
}
