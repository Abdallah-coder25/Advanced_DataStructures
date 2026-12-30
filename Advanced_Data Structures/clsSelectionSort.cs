using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Data_Structures
{
    // The selection sort algorithm is a simple and intuitive sorting algorithm that works by repeatedly finding the minimum element from the unsorted portion of the array and moving it to the sorted portion.
    // It has a time complexity of O(n^2) in the average and worst cases, making it inefficient for large datasets.
    // However, it is easy to understand and implement, making it a good choice for small arrays or educational purposes.
    public class clsSelectionSort
    {
        static public Array Sort(int[] arr)
        {
            //int[] newarr = arr.OrderBy(x=>x).ToArray();
            //return newarr;

            if (arr.Length == 0)
            {
                Console.WriteLine("Array is empty");
                return arr;
            }

            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    (arr[i], arr[minIndex]) = (arr[minIndex], arr[i]);
                }
            }

            return arr;
        }
    }
}
