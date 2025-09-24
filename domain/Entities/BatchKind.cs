namespace Domain.Entities;

public class BatchKind
{
    public string Kind { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TakeCount { get; set; }
    public bool Enabled { get; set; }
    public int Priority { get; set; }
}
