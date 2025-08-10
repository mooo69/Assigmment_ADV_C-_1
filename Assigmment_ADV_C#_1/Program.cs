#region OptimizedBubbleSort
/*
 * Q1
 * using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 3, 8, 4, 2 };

        Console.WriteLine("قبل الترتيب:");
        PrintArray(numbers);

        int n = numbers.Length;
        bool swapped;

        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                if (numbers[j] > numbers[j + 1])
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;

                    swapped = true;
                }
            }

            if (!swapped)
            {
                break;
            }
        }

        Console.WriteLine("بعد الترتيب:");
        PrintArray(numbers);
    }

    static void PrintArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
}*/
#endregion
