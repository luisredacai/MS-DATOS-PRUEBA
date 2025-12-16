namespace domain.Entities;
public class ClientContactCrmCreate
{
    public int CodTipoSaludo { get; set; }
    public int CodCliente { get; set; }
    public string CodTipoContacto { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public int? RepresentanteLegal { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public int CodTipoDocumento { get; set; }
    public string FechaNacimiento { get; set; } = string.Empty;
    public int? NoLlamar { get; set; }
    public string Observacion { get; set; } = string.Empty;
    public int? CodIntranet { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public int? FlgRegistroMasivo { get; set; }
    public int? FlgVerPortal { get; set; }
    public int? CodTipoCargo { get; set; }
    public string DescNumeroPartida { get; set; } = string.Empty;
    public string DescNumeroAsiento { get; set; } = string.Empty;
    public string DescApellidoPaterno { get; set; } = string.Empty;
    public string DescApellidoMaterno { get; set; } = string.Empty;
    public string DescPerfilLinkedin { get; set; } = string.Empty;
}
