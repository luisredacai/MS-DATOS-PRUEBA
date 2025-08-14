namespace Domain.Entities;

public class ContactFilter
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}