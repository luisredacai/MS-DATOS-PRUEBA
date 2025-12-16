namespace domain.Entities;
public class PhoneContactCrmCreate
{
    public int CodContacto { get; set; }
    public int EsPrincipal { get; set; }
    public string NumeroTelefono { get; set; } = string.Empty;
    public string NumeroAnexo { get; set; } = string.Empty;
    public int CodTipoTelefono { get; set; }
    public int? CodTipoOperador { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
}
