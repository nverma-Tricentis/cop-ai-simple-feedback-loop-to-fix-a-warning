namespace TodoApp;

public class TodoItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }

#pragma warning disable CS0414
    private int _internalId = 0;
#pragma warning restore CS0414

    public void MarkComplete()
    {
        IsCompleted = true;
    }

    public override string ToString()
    {
        var status = IsCompleted ? "[x]" : "[ ]";
        return $"{status} {Title}";
    }
}
