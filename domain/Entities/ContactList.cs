namespace Domain.Entities;

public class ContactList
{
    public int idCliente { get; set; }
    public int idContacto { get; set; }
    public string detalleContacto { get; set; } = string.Empty;
    public bool autorizado { get; set; }
}