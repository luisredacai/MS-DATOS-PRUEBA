namespace Application.DTO.Server;

public class ServerFilterRequestDto
{
    public string? Environment { get; set; }
    public string? ServerType { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
} 