namespace dz_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            int[] arr1 = { 1, 0, 4, 7, 0, 5 };

            ArrayCompressor.PrintArray(arr1);

            ArrayCompressor.Compress(arr1);
            Console.WriteLine($"После изменения:");

            ArrayCompressor.PrintArray(arr1);
            Console.WriteLine();

            //задание 2
            int[] arr2 = { -1, 1, 0, -2, -5, 4, 7, 0, -3, 5 };

            ArrayTransfomer.PrintArray(arr2);

            ArrayTransfomer.Transform(arr2);
            Console.WriteLine($"После изменения:");

            ArrayTransfomer.PrintArray(arr2);
            Console.WriteLine();

            //задание 3
            int[] arr3 = { 1, 2, 3, 4, 5, 7, 0, 3, 5 };

            ArrayFinder.PrintArray(arr3);

            Console.Write($"Введите число: ");
            int number = int.Parse(Console.ReadLine());

            int count = ArrayFinder.Finder(arr3, number);
            Console.WriteLine($"Число {number} встречается в массиве {count} раз(а)");
            Console.WriteLine();

            //задание 4
            int[,] matrix = {
                { 1, 2, 4, 0 },
                { 8, 6, 7, 8 },
                { 9, 7, 3, 2 },
                { 3, 2, 9, 7 }
            };

            MatrixColumnSwapper.PrintMatrix(matrix);

            Console.Write("Введите номер первого столбца для обмена (0-3): ");
            int col1 = int.Parse(Console.ReadLine());
            Console.Write("Введите номер второго столбца для обмена (0-3): ");
            int col2 = int.Parse(Console.ReadLine());

            MatrixColumnSwapper.SwapColumns(matrix, col1, col2);
            MatrixColumnSwapper.PrintMatrix(matrix);

            Console.Write("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();

        }
    }
}
