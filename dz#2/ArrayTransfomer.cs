using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_2
{
    public class ArrayTransfomer
    {
        public static void Transform(int[] arr)
        {
            if (arr == null || arr.Length == 0) return;

            int[] TempArr = new int[arr.Length];
            int NegativeIndex = 0;
            int PositiveIndex = arr.Length - 1;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 0)
                {
                    TempArr[NegativeIndex] = arr[i];
                    NegativeIndex++;
                }
                else
                {
                    TempArr[PositiveIndex] = arr[i];
                    PositiveIndex--;
                }
            }

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = TempArr[i];
            }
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
