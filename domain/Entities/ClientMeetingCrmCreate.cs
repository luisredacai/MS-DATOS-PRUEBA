using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientMeetingCrmCreate
{
    public int CodigoCliente { get; set; }
    public string Asunto { get; set; }
    public string Descripcion { get; set; }
    public string FechaInicio { get; set; }
    public string FechaFin { get; set; }
    public int DuracionHoras { get; set; }
    public int DuracionMinutos { get; set; }
    public string RepetirDiasSemana { get; set; }
    public int CodigoTipoEstado { get; set; }
    public int CodigoTipoReunion { get; set; }
    public int CodigoTipoRepetirFrecuencia { get; set; }
    public int? RepetirIntervalo { get; set; }
    public int? CodigoTipoRepetir { get; set; }
    public string? RepetirFechaHasta { get; set; }
    public int RepetirCantidad { get; set; }
    public int CodigoTipoHoraAlertaEmergente { get; set; }
    public int CodigoTipoHoraAlertaCorreo { get; set; }
    public int CodigoReunionPadre { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
    public int IdContactoActividad { get; set; }
    public int? DireccionId { get; set; }
    public int FlgAsignacionReunion { get; set; }
    public int? CodigoMotivoEliminacion { get; set; }
    public string DescripcionMotivoEliminacion { get; set; }
}
