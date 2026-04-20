using System;
class Program
{
    static void InjectionSort(ref int[] array)
    {
        int n = array.Length;
        int[] newArray = new int[n];
        for (int i = 0; i < n; i++)
        {
            newArray[array[i]] = array[i];
        }
        array = newArray;
    }

    static void Main()
    {
        int[] arr = { 4, 8, 1, 3, 6, 0, 9, 2, 5, 7 };
        Console.WriteLine("Original Array:");
        PrintArray(arr);
        InjectionSort(ref arr);
        Console.WriteLine("\nSorted Array:");
        PrintArray(arr);
    }
    static void PrintArray(int[] arr)
    {
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}
