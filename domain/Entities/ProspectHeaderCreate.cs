using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectHeaderCreate
{
    public string NombreCabecera { get; set; } = string.Empty;
    public int? IdEstado { get; set; }
    public int? IdUsuarioCreacion { get; set; }
}

