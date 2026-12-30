using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Data_Structures
{
    public class clsInsertionSort
    {
        // The insertion sort algorithm is a simple and intuitive sorting algorithm that works by building a sorted portion of the array one element at a time.
        // It has a time complexity of O(n^2) in the average and worst cases, making it inefficient for large datasets.
        // However, it is efficient for small arrays or nearly sorted arrays, and it is stable and in-place.
        // In some case it have a time complexity O(n) , example when the array is already sorted
        static public int[] Sort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; ++i)
            {
                int key = arr[i];
                int j = i - 1;
                // Move elements of arr[0..i-1], that are greater than key,
                // to one position ahead of their current position
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j = j - 1;
                }
                arr[j + 1] = key;
            }
            return arr;
        }
    }
}
