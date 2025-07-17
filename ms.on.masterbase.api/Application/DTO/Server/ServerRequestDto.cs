using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Server;

public class ServerRequestDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string IpAddress { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Environment { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? OperatingSystem { get; set; }
    
    [Required]
    [StringLength(50)]
    public string ServerType { get; set; } = string.Empty;
    
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Active";
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [StringLength(100)]
    public string? Location { get; set; }
    
    [StringLength(100)]
    public string? Owner { get; set; }
    
    [StringLength(100)]
    public string? MaintenanceWindow { get; set; }
    
    public DateTime? LastHealthCheck { get; set; }
    
    public string? Specifications { get; set; }
} 