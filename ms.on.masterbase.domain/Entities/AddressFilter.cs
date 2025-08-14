namespace Domain.Entities;

public class AddressFilter
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}
