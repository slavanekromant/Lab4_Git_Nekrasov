namespace Lab2_ArraysSort;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Лабораторная работа №2: Обработка массивов (Некрасов) ===");
        int[] data = [42, -7, 15, 0, 88, 23, -19, 54, 11];
        Console.WriteLine("Исходный массив: " + string.Join(", ", data));

        BubbleSort(data);
        Console.WriteLine("Отсортированный массив: " + string.Join(", ", data));
    }

    static void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                }
            }
        }
    }
}
