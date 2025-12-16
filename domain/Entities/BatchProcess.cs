namespace domain.Entities;
public class BatchProcess
{
    public string batch_id { get; set; } = string.Empty;
    public string transaction_id { get; set; } = string.Empty;
    public int job_type_id { get; set; }
    public int size { get; set; }
    public string status { get; set; } = string.Empty;
    public int attempts { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime ready_at { get; set; }
}
