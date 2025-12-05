using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectList
{
    public int IdMasivoProspecto { get; set; }
    public string NombreCarga { get; set; } = string.Empty;
    public string FechaHoraCarga { get; set; } = string.Empty;
    public string EsActivo { get; set; } = string.Empty;
    public string EstadoCargaNombre { get; set; } = string.Empty;
    public int? CantidadArchivos { get; set; }
    public int? CantidadRegistrosValidos { get; set; }
    public int? CantidadRegistrosFallidos { get; set; }
}
