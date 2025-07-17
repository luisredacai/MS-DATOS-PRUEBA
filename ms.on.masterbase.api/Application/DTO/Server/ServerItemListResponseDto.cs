namespace Application.DTO.Server;

public class ServerItemListResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string? OperatingSystem { get; set; }
    public string ServerType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string? Owner { get; set; }
    public string? MaintenanceWindow { get; set; }
    public DateTime? LastHealthCheck { get; set; }
    public string? Specifications { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
} 