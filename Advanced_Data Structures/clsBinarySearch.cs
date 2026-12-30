using System;

namespace Advanced_Data_Structures
{
    //Describe the binary search proccess :
    // Binary search is an efficient search algorithm that works on sorted arrays.
    // It repeatedly divides the search interval in half, comparing the target value to the middle element of the array.
    // If the target value is equal to the middle element, the search is successful.
    // If the target value is less than the middle element, the search continues in the left half of the array; otherwise, it continues in the right half.
    // This process continues until the target value is found or the search interval is empty.
    public class clsBinarySearch
    {
        // { 1 , 2 , 3 ,4 ,5}
        static public int Search(int[] arr, int number)
        {
           int start = 0, end = arr.Length - 1;
           while (start <= end)
            {
                int midle = start + (end - start) / 2;

                if (arr[midle] == number)
                    return midle;

                if (arr[midle] < number)
                    start = midle + 1;
                else
                    end = midle - 1;
            }
            return -1;
        }
    }
}
