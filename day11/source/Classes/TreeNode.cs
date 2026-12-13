namespace day11.Classes;

public class TreeNode<T>
{
    public T Value { get; set; }

    public List<TreeNode<T>> Children { get; set; }

    public TreeNode(T value)
    {
        Value = value;
        Children = [];
    }

    public void AddChild(TreeNode<T> child)
    {
        Children.Add(child);
    }
}