namespace domain.Entities;

public class ContactByIdList
{
    public int IdCliente { get; set; }
    public int IdContacto { get; set; }
    public string DetalleContacto { get; set; } = string.Empty;
    public bool Autorizado { get; set; }
}