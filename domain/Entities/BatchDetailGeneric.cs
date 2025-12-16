namespace domain.Entities;

public sealed class BatchDetailGeneric
{
    public int job_type_id { get; set; }
    public int item_id { get; set; }
    public string batch_id { get; set; } = string.Empty;
    public string status { get; set; } = string.Empty;
    public int attempts { get; set; }
    public DateTime next_attempt_at { get; set; }
    public string lease { get; set; } = string.Empty;  // null permitido
    public object? payload { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
}
