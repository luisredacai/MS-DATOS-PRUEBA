namespace Domain.Entities;

public class ContactoFilter
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}