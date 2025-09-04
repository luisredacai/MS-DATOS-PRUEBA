namespace Domain.Entities;

public class AddressByIdList
{
    public int idDireccion { get; set; }
    public string detalleDireccion { get; set; } = string.Empty;
    public string nombreVia { get; set; } = string.Empty;
    public string numeroVia { get; set; } = string.Empty;
}
