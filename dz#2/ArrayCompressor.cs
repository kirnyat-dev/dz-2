using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_2
{
    public class ArrayCompressor
    {
        public static void Compress(int[] arr)
        {
            if (arr == null || arr.Length == 0) return;

            int WriteIndex = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != 0)
                {
                    arr[WriteIndex] = arr[i];
                    WriteIndex++;
                }
            }
            for (int i = WriteIndex; i < arr.Length; i++)
            {
                arr[i] = -1;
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
