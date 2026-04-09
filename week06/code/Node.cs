public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    /// <summary>
    /// Insert value into BST (no duplicates allowed)
    /// </summary>
    public void Insert(int value)
    {
        // Prevent duplicates
        if (value == Data)
            return;

        if (value < Data)
        {
            if (Left == null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            if (Right == null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    /// <summary>
    /// Check if value exists in BST
    /// </summary>
    public bool Contains(int value)
    {
        if (value == Data)
            return true;

        if (value < Data)
        {
            if (Left == null)
                return false;
            return Left.Contains(value);
        }
        else
        {
            if (Right == null)
                return false;
            return Right.Contains(value);
        }
    }

    /// <summary>
    /// Get height of the tree
    /// </summary>
    public int GetHeight()
    {
        int leftHeight = Left == null ? 0 : Left.GetHeight();
        int rightHeight = Right == null ? 0 : Right.GetHeight();

        return Math.Max(leftHeight, rightHeight) + 1;
    }
}