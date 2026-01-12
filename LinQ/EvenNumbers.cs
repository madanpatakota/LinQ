using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LinQ
{
    class EvenNumbers
    {

        public void EvenNumbersBeforeLinQ() {

            // List of numbers 
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // even numbers

            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine(number);
                }
            }

        }


        public void EvenNumbersAfterLinQ()
        {
            // List of numbers 
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // even numbers

            //foreach (int number in numbers)
            //{
            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}


            //
            //select id , name from Customers 
            var evennumbers = from number in numbers where number % 2 == 0 select number;


            // from number in numbers    --> it take each number from numbes
            // where number %2 == 0      --> it filter the numbers based on condition(even numbers)
            // select number             --> it select the numbers after filtering



        }



        public static void EvenNumbersAfterLinQWithLambdaExpression()
        {
            // List of numbers 
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // even numbers

            //foreach (int number in numbers)
            //{
            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}


            //
            //select id , name from Customers 
            //var evennumbers = from number in numbers where number % 2 == 0 select number;
            var numbers1 = numbers.Where(number => 4 > (number-4));  // even numbers





            // from number in numbers    --> it take each number from numbes
            // where number %2 == 0      --> it filter the numbers based on condition(even numbers)
            // select number             --> it select the numbers after filtering



        }

        static void Main()
        {

            EvenNumbersAfterLinQWithLambdaExpression();
        }


    }
}
