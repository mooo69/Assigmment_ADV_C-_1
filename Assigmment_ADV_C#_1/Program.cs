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


#region GenericRangeClass
//q2
/*

using System;

class  Range<T> where T : IComparable<T>
{
    private T min;
    private T max ;

    public Range(T minimum,T maximum)
    {
        min =minimum;
        max = maximum;
    }

    public bool IsInRange(T value)
    {
        return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
    }

    public double Length()
    {
        double minVal= Convert.ToDouble(min);
        double maxVal = Convert.ToDouble(max);
        return maxVal-minVal;
    }
}

class Program
{
    static void Main ()
    {
       Range<int> intRange = new Range<int>(5, 15);
        Console.WriteLine(intRange.IsInRange(10));
       Console.WriteLine(intRange.Length());

        Range<double> doubleRange = new Range<double>(1.5, 4.5);
        Console.WriteLine(doubleRange.IsInRange(5.0));
       Console.WriteLine(doubleRange.Length());
   }
}*/
#endregion
