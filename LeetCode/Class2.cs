using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace ArraysCont;

public class Solution2
{
    // Try with O(1) space next.
    // public static void Rotate(int[] arr, int steps)
    // {
    //     int[] newArr = new int[arr.Length];

    //     for (int i = 0; i < arr.Length; i++)
    //     {
    //         int nextNewInd = i + steps;
    //         if (nextNewInd > arr.Length - 1)
    //         {
    //             nextNewInd = nextNewInd - arr.Length;
    //         }
    //         newArr[nextNewInd] = arr[i];
    //     }
    //     arr = newArr;
    // }
    // Reverse Array.
    private static void Reverse(int[] array, int start, int end)
    {
        while (start < end)
        {
            int tmp = array[start];
            array[start] = array[end];
            array[end] = tmp;

            start++; end--;
        }
    }
    public static void Rotate(int[] arr, int steps)
    {
        // shorten steps for brevity.
        if (steps == 0 || arr.Length < 2) return;
        steps = steps % arr.Length;
        // [1,2,3,4,5,6,7] and steps is 3 => [5,6,7,1,2,3,4]
        // how does reversing this help us?
        // after reversing the whole array, we have our correct start and end index, just backwards pieces
        // reversing again both portions gets us our correct answer.
        Reverse(arr, 0, arr.Length - 1);
        // 2. Reverse from start to Steps - 1 (first portion correct now)
        Reverse(arr, 0, steps - 1);

        // 3. Reverse from steps to end (second portion correct now.)
        Reverse(arr, steps, arr.Length - 1);
        Console.WriteLine("Terminado");
    }
}