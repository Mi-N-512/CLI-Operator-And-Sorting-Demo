using System.Runtime.ConstrainedExecution;

namespace OperatorOverloading2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            AddNum addNum1 = new AddNum(3, 10);
            AddNum addNum2 = new AddNum(10, 13);
            AddNum addNum3 = addNum1 + addNum2;

            int[] numbers = { 34, 7, 23, 32, 5, 62, 32 };

            Console.WriteLine("Original Array:");
            PrintArray(numbers);

            QuickSort(numbers, 0, numbers.Length - 1);

            Console.WriteLine("\nSorted Array:");
            PrintArray(numbers);
        }
        static void QuickSort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = Partition(array, left, right);

                // Recursively sort elements before and after partition
                QuickSort(array, left, pivotIndex - 1);
                QuickSort(array, pivotIndex + 1, right);
            }
        }

        static int Partition(int[] array, int left, int right)
        {
            int pivot = array[right]; // Choose last element as pivot
            int i = left - 1;         // Pointer for smaller element

            for (int j = left; j < right; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, right);
            return i + 1; // Return pivot index
        }

        static void Swap(int[] array, int a, int b)
        {
            int temp = array[a];
            array[a] = array[b];
            array[b] = temp;
        }

        static void PrintArray(int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }
}

