using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fizzbuzz_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                * create a for loop from 1 - x (15)
                * 3 and 5 = FizzBuzz
                * 3 = Fizz //if number is divisible by 3
                * 5 = Buzz //if number is divisible by 5
                * else = number   
                * use modulus operator - %
            */
            /*
            for (int x = 1; x <= 15; x++) 

            {
                if (x % 3  == 0 && x % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (x % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (x % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(x);
                }
            }
            */

            //more efficient:

            bool ThreeDiv = false;
            bool FiveDive = false;

            for (int x = 1; x <= 100; x++)
            {

                ThreeDiv = x % 3 == 0;
                FiveDive = x % 5 == 0;
                if (ThreeDiv && FiveDive)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (ThreeDiv)
                {
                    Console.WriteLine("Fizz");
                }
                else if (FiveDive)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(x);
                }
            }

        }
    }
}
