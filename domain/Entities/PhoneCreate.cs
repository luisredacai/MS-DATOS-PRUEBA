namespace Domain.Entities;

public class PhoneCreate
{
    public string numeroTelefono { get; set; } = string.Empty;
    public int idTipoTelefono { get; set; }
    public int estado { get; set; }
    public int usuarioCreacion { get; set; }
    public int idContacto { get; set; }
}