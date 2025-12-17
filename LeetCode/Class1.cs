namespace MaxBinaryTreeDepth;


public class TreeNode {
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
        this.val = val;
        this.left = left;
        this.right = right;
    }
 }

public class Solution1
{
    public static int MaxDepth(TreeNode root)
    {
        if (root == null) return 0;
        int maxDepthLeft = MaxDepth(root.left);
        int maxDepthRight = MaxDepth(root.right);
        return 1 + Math.Max(maxDepthLeft, maxDepthRight);
    }

    public static bool IsSameTree(TreeNode a, TreeNode b)
    {
        
        if (a == null || b == null) return a == b;

        bool isSameLeft = IsSameTree(a.left, b.left);
        bool isSameRight = IsSameTree(a.right, b.right);

        return a.val == b.val && (isSameLeft && isSameRight);
    }
}
