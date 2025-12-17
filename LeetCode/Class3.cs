using System;
using System.Security.Cryptography.X509Certificates;

namespace LeetCode;

public class Class3
{
    public static int[] TwoSum_Slow(int[] nums, int target)
    {
        // for each x, find a value y which is target - x.
        for (int i = 0; i < nums.Length; i++)
        {
            int x = nums[i];
            for (int j = 0; j < nums.Length; j++)
            {
                if (j == i) continue;
                int y = nums[j];
                if (y == target - x)
                {
                    return [x,y];
                }
            }
        }
        return [0,1];
    }

    public static int[] TwoSum_Dictionary(int[] nums, int target)
    {
        Dictionary<int, int> dict = new();

        dict[nums[0]] = 0;

        for(int i = 1; i < nums.Length; i++)
        {
            if (dict.ContainsKey(target - nums[i])) return [dict[target - nums[i]], i];
            // Add ourselves each time. THEN for each subsequent number, we can check if the complement exists.
            dict[nums[i]] = i;
        }

        return Array.Empty<int>();
    }
}
