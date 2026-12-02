public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // Problem 1: a value that is already in the tree is ignored, so the tree
        // only holds unique values (a sorted set).
        if (value == Data)
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // Base case: this node holds the value we are looking for.
        if (value == Data)
            return true;

        // Smaller problem: a smaller value can only be in the left subtree and a larger
        // value can only be in the right subtree. If that subtree is empty, the value
        // is not in the tree.
        if (value < Data)
            return Left is not null && Left.Contains(value);

        return Right is not null && Right.Contains(value);
    }

    public int GetHeight()
    {
        // The height of a node is 1 (for this node) plus the height of its taller subtree.
        // A missing subtree (null) has a height of 0, which is the base case.
        var leftHeight = Left?.GetHeight() ?? 0;
        var rightHeight = Right?.GetHeight() ?? 0;

        return 1 + Math.Max(leftHeight, rightHeight);
    }
}