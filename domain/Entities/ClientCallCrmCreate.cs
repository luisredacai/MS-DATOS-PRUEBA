using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCallCrmCreate
{
    public int CodCliente { get; set; }
    public string Asunto { get; set; }
    public string Descripcion { get; set; }
    public int CodTipoEstado { get; set; }
    public int CodTipoLlamada { get; set; }
    public string FechaInicio { get; set; }
    public string FechaFin { get; set; }
    public int DuracionHoras { get; set; }
    public int DuracionMinutos { get; set; }
    public int CodTipoRepetirFrecuencia { get; set; }
    public int RepetirIntervalo { get; set; }
    public int? CodTipoRepetir { get; set; }
    public string RepetirFechaHasta { get; set; }
    public int? RepetirCantidad { get; set; }
    public string RepetirDiasSemana { get; set; }
    public int CodTipoHoraAlertaEmergente { get; set; }
    public int CodTipoHoraAlertaCorreo { get; set; }
    public int? CodLlamadaPadre { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
    public int IdContactoActividad { get; set; }
}