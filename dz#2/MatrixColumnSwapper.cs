using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_2
{
    internal class MatrixColumnSwapper
    {
        public static void SwapColumns(int[,] matrix, int col1, int col2)
        {
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (col1 < 0 || col1 >= cols || col2 < 0 || col2 >= cols)
            {
                Console.WriteLine("Ошибка, некорректные индексы столбцов");
                return;
            }

            for (int i = 0; i < rows; i++)
            {
                int temp = matrix[i, col1];
                matrix[i, col1] = matrix[i, col2];
                matrix[i, col2] = temp;
            }
        }
        public static void PrintMatrix(int[,] matrix)
        {
            Console.WriteLine($"Матрица: ");
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
