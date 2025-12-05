using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectList
{
    public int InIdMasivoProspecto { get; set; }
    public string VcNombreCarga { get; set; } = string.Empty;
    public string DtFechaHoraCarga { get; set; } = string.Empty;
    public string DtFechaRespuesta { get; set; } = string.Empty;
    public decimal? DeCosto { get; set; }
    public decimal? DeTipoCambio { get; set; }
    public int? InNumeroDia { get; set; }
    public string VcObservacion { get; set; } = string.Empty;
    public string VcTipoTecnologia { get; set; } = string.Empty;
    public string VcEstadoVigencia { get; set; } = string.Empty;
}
