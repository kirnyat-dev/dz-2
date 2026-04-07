using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_2
{
    public class ArrayFinder
    {
        public static int Finder(int[] arr, int number)
        {
            int Count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == number)
                {
                    Count++;
                }
            }
            return Count;
        }
        public static void PrintArray(int[] arr)
        {
            Console.Write($"Массив: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();
        }
    }
}
