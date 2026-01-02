using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class KeepContactCreate
{
    public int CliCodigo { get; set; }
    public int ContCodigo { get; set; }
    public int CodIntraContacto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Telefono1 { get; set; } = string.Empty;
    public string Telefono2 { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public string Trato { get; set; } = string.Empty;
    public string Inactivo { get; set; }
    public bool EnvioEmail { get; set; }
    public string EstadoContacto { get; set; } = string.Empty;
    public string UsuarioRegistro { get; set; } = string.Empty;
}
