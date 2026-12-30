using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Data_Structures
{
    public class clsBubbleSort
    {
        // Bubble sort is a simple sorting algorithm that repeatedly steps through the list,
        // compares adjacent elements and swaps them if they are in the wrong order.
        // The pass through the list is repeated until the list is sorted.
        // The algorithm gets its name because smaller elements "bubble" to the top of the list.
        static public Array Sort(int[] arr)
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("Array is empty or null");
                return arr;
            }
            int n = arr.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j] , arr[j + 1]) = (arr[j + 1], arr[j]);
                        //int temp = arr[j];
                        //arr[j] = arr[j + 1];
                        //arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }

            return arr;
        
    }
    }
}
