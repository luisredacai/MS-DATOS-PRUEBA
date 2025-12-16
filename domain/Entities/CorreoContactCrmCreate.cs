namespace domain.Entities;
public class CorreoContactCrmCreate
{
    public int CodContacto { get; set; }
    public string DireccionCorreo { get; set; } = string.Empty;
    public string TipoCorreo { get; set; } = string.Empty;
    public int? Principal { get; set; }
    public int? EnvioAlertaTelefonia { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public int? FlgAccesoPortal { get; set; }
    public string Modules { get; set; } = string.Empty;
}
