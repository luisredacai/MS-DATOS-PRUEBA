namespace domain.Entities;
public class BatchDetail
{
    public int job_type_id { get; set; }
    public int item_id { get; set; }
    public string batch_id { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int attempts { get; set; }
    public DateTime next_attempt_at { get; set; }
    public string Lease { get; set; } = string.Empty;   // null permitido
    public Payload? payload { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
}

public class Payload
{
    public int? InIdSimulator { get; set; }
    public int? InIdResultadoAsignacion { get; set; }
    public int? InIdTipoTecnologia { get; set; }
    public int? InIdServicio { get; set; }
    public string VcNombreServicio { get; set; } = string.Empty;
    public string VcAlias { get; set; } = string.Empty;
    public decimal? DeLatitud { get; set; }
    public decimal? DeLongitud { get; set; }
    public string VcUsuarioCreacion { get; set; } = string.Empty;
    public int? BiEsProvincia { get; set; }
    public string VcMedioFisico { get; set; } = string.Empty;
    public string VcNombreProvincia { get; set; } = string.Empty;
    public int? InTieneHilo { get; set; }
    public int? InTipoInstalacion { get; set; }
    public string VcTicketReenvio { get; set; } = string.Empty;
    public string VcRazonSocial { get; set; } = string.Empty;
    public string VcNumeroDocumento { get; set; } = string.Empty;
}
