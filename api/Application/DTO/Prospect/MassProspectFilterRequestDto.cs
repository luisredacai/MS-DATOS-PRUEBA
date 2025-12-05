namespace api.Application.DTO.Prospect;

public class MassProspectFilterRequestDto
{
    public string FechaInicio { get; set; } = string.Empty;
    public string FechaFinal { get; set; } = string.Empty;
    public int? IdEstado { get; set; } 
    public string Solicitud { get; set; } = string.Empty;
    public int? Page { get; set; } 
    public int? PageSize { get; set; }
}

