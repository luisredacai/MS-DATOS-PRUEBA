using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class CorreoContactCrmCreate
{
    public int CodContacto { get; set; }
    public string DireccionCorreo { get; set; }
    public string TipoCorreo { get; set; }
    public int? Principal { get; set; }
    public int? EnvioAlertaTelefonia { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
    public int? FlgAccesoPortal { get; set; }
    public string Modules { get; set; }
}

