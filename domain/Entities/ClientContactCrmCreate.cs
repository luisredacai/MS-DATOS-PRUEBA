using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientContactCrmCreate
{
    public int CodTipoSaludo { get; set; }
    public int CodCliente { get; set; }
    public string CodTipoContacto { get; set; }
    public string Cargo { get; set; }
    public int? RepresentanteLegal { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string NumeroDocumento { get; set; }
    public int CodTipoDocumento { get; set; }
    public string FechaNacimiento { get; set; }
    public int? NoLlamar { get; set; }
    public string Observacion { get; set; }
    public int? CodIntranet { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
    public int? FlgRegistroMasivo { get; set; }
    public int? FlgVerPortal { get; set; }
    public int? CodTipoCargo { get; set; }
    public string DescNumeroPartida { get; set; }
    public string DescNumeroAsiento { get; set; }
    public string DescApellidoPaterno { get; set; }
    public string DescApellidoMaterno { get; set; }
    public string DescPerfilLinkedin { get; set; }
}

