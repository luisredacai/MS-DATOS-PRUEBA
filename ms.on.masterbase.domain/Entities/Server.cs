using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Server
{
    public int Id { get; set; }
    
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
    
    public DateTime CreatedAt { get; set; }
    
    [Required]
    [StringLength(100)]
    public string CreatedBy { get; set; } = string.Empty;
    
    public DateTime UpdatedAt { get; set; }
    
    [Required]
    [StringLength(100)]
    public string UpdatedBy { get; set; } = string.Empty;
    
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    
    [StringLength(100)]
    public string? DeletedBy { get; set; }
}

public static class ServerConstants
{
    public static class Environments
    {
        public const string Development = "Development";
        public const string Testing = "Testing";
        public const string Staging = "Staging";
        public const string Production = "Production";
        
        public static readonly string[] All = { Development, Testing, Staging, Production };
    }
    
    public static class ServerTypes
    {
        public const string Web = "Web";
        public const string Database = "Database";
        public const string Application = "Application";
        public const string File = "File";
        public const string DomainController = "Domain Controller";
        public const string Backup = "Backup";
        public const string Monitoring = "Monitoring";
        public const string LoadBalancer = "Load Balancer";
        public const string Proxy = "Proxy";
        public const string Other = "Other";
        
        public static readonly string[] All = { Web, Database, Application, File, DomainController, Backup, Monitoring, LoadBalancer, Proxy, Other };
    }
    
    public static class Statuses
    {
        public const string Active = "Active";
        public const string Inactive = "Inactive";
        public const string Maintenance = "Maintenance";
        public const string Decommissioned = "Decommissioned";
        
        public static readonly string[] All = { Active, Inactive, Maintenance, Decommissioned };
    }
} 