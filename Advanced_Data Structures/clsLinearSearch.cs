using System;

namespace Advanced_Data_Structures
{
    public class clsLinearSearch
    {
        //Describe the linear search proccess : 
        // Linear search is a simple search algorithm that checks each element in the array sequentially until the target element is found or the end of the array is reached.
        static public int Search(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
