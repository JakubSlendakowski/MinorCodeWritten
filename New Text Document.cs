using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace QuickSort
{
    class QuickSort
    {
        static public int Partition(int[] numbers, int lside, int rside)
        {
            int pivot = numbers[lside];
            while (true)
            {
                while (numbers[lside] < pivot)
                    lside++;
                while (numbers[rside] > pivot)
                    rside--;
                if (lside < rside)
                {
                    int temp = numbers[rside];
                    numbers[rside] = numbers[lside];
                    numbers[lside] = temp;
                }
                else
                {
                    return rside;
                }
            }
        }
        static public void SortQuick(int[] arr, int lside, int rside)
        {
            
            if (lside < rside)
            {
                int pivot = Partition(arr, lside, rside);
                if (pivot > 1)
                    SortQuick(arr, lside, pivot - 1);
                if (pivot + 1 < rside)
                    SortQuick(arr, pivot + 1, rside);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("\nProgram typu quicksort");
            Console.Write("\n\nWpisz liczbe pozycji w tabeli: ");
            int max = Convert.ToInt32(Console.ReadLine());
            int[] numbers = new int[max];
            for (int i = 0; i < max; i++)
            {
                Console.Write("\nWpisz pozycje numeru [" + (i + 1).ToString() + "]: ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.Write("Wpisane Numery: ");
            Console.Write("\n");
            for (int k = 0; k < max; k++)
            {
                Console.Write(numbers[k] + " ");
             Console.Write("\n");
            }
            Console.WriteLine("Posortowana wersja:");
            SortQuick(numbers, 0, max - 1);
            for (int i = 0; i < max; i++)
                Console.WriteLine(numbers[i]);
            Console.ReadLine();

        }

    }

}