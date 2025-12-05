namespace api.Application.DTO.Prospect;

public class MassProspectFilterRequestDto
{
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinal { get; set; }
    public int Estado { get; set; }
    public string Solicitud { get; set; } = string.Empty;
    public int Page { get; set; }
    public int PageSize { get; set; }
}

