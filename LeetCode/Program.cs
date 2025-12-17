using MaxBinaryTreeDepth;
using ArraysCont;
// TreeNode node = new TreeNode(
//     0,
//     new TreeNode(
//         0,
//         new TreeNode(),
//         new TreeNode()
//     ),
//     new TreeNode(
//         0,
//         new TreeNode(),
//         new TreeNode(
//             0,
//             new TreeNode(),
//             null
//         )
//     )
// );

// int maxDepth = Solution1.MaxDepth(node);
// Console.WriteLine("Max depth {0}", maxDepth);

// TreeNode first = new TreeNode(1, new TreeNode(2, new TreeNode(), null));

// TreeNode second = new TreeNode(1, new TreeNode(2, new TreeNode(), null));

// bool equal = Solution1.IsSameTree(first, second);
// Console.WriteLine("Is equal {0}", equal);

// second = new TreeNode(1, new TreeNode(2, new TreeNode(3, new TreeNode(), null), null));
// equal = Solution1.IsSameTree(first, second);
// Console.WriteLine("Is equal {0}", equal);

// ROTATE ARRAY

int[] arr = new int[]{1,2,3,4,5,6,7,8,9,10,11};
int steps = 5;

Solution2.Rotate(arr, steps);

int[] nums = new int[]{0};
steps = 1;

Solution2.Rotate(nums, steps);

// int[] expected = new int[]{5,6,7,1,2,3,4};
// Console.WriteLine("Rotated array {0}, expected {1}", String.Join(",", arr), String.Join(",", expected));

// TWO SUM
// Example 1:

// Input: nums = [2,7,11,15], target = 9
// Output: [0,1]
// Explanation: Because nums[0] + nums[1] == 9, we return [0, 1].
// Example 2:

// Input: nums = [3,2,4], target = 6
// Output: [1,2]
// Example 3:

// Input: nums = [3,3], target = 6
// Output: [0,1]

