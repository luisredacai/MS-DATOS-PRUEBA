namespace Domain.Entities;

public class DireccionFilter
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}
