using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { -5, -1, 3, 5, 7, 2, 8, 0 };
            int sum = 0;
            int min = numbers[0];
            int count = 0;
            int notZero = 0;
            int oddIndexCnt = 0;
            int positiveIndex = -1;


            // davaleba 1

            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }

            Console.WriteLine("sum: " + sum);

            // davaleba 2

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                {
                    min = numbers[i];
                }
            }

            Console.WriteLine("min: " + min);


            // davaleba 3

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] % 2 != 0) 
                {
                    count++;
                }
            }

            Console.WriteLine("odd numbers count: " + count);


            // davaleba 4

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)  
                {
                    notZero++;
                }
            }



            Console.WriteLine("Count of not zero: " + notZero);


            // davaleba 5

            for (int i = 1; i < numbers.Length; i += 2) 
            {
                oddIndexCnt++;
            }

            Console.WriteLine("odd index count: " + oddIndexCnt);

            // davaleba 6

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > 0)   
                {
                    positiveIndex = i;
                    break;            
                }
            }

            Console.WriteLine("First positive number index: " + positiveIndex);


        }
    }
}