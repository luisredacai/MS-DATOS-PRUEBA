using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectFilter
{
    public string FechaInicio { get; set; } = string.Empty;
    public string FechaFinal { get; set; } = string.Empty;
    public int? IdEstado { get; set; }
    public string Solicitud { get; set; } = string.Empty;
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

