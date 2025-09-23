namespace Domain.Entities;

public class BatchItem
{
    public string BatchId { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING";
    public int Attempts { get; set; }
    public DateTime NextAttemptAt { get; set; }
    public Lease? Lease { get; set; }
    public string? IdempotencyKey { get; set; }
    public Payload Payload { get; set; } = new();
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// Objeto anidado Lease
public class Lease
{
    public string? Owner { get; set; }
    public DateTime? Until { get; set; }
}

// Objeto anidado Payload
public class Payload
{
    public int N { get; set; }
    public string Note { get; set; } = string.Empty;
}
