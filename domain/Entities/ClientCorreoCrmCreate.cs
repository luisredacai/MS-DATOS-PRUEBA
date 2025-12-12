using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCorreoCrmCreate
{
    public int CodigoCorreo { get; set; }
    public int CodigoCliente { get; set; }
    public string DireccionCorreo { get; set; }
    public string TipoCorreo { get; set; }
    public int? EsPrincipal { get; set; }
    public int? EstadoRegistro { get; set; }
    public string? UsuarioCreacion { get; set; }
    public string? FechaCreacion { get; set; }
    public string? UsuarioActualizacion { get; set; }
    public string? FechaActualizacion { get; set; }
}
