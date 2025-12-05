using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectDetailList
{
    public int? IdArchivoProspecto { get; set; }
    public int IdMasivoProspecto { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public int? CantidadTotal { get; set; }
    public int? CantidadValido { get; set; }
    public int? CantidadObservado { get; set; }
    public string ResultadoArchivo { get; set; } = string.Empty;
    public string RutaArchivo { get; set; } = string.Empty;
    public int EsActivo { get; set; }
    public string FechaHoraCreacion { get; set; } = string.Empty;
    public string NombreUsuarioCreacion { get; set; } = string.Empty;
    public string FechaHoraModificacion { get; set; } = string.Empty;
    public string NombreUsuarioModificacion { get; set; } = string.Empty;
}

