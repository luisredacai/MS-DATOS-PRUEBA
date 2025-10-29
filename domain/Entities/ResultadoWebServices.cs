namespace domain.Entities;

public class ResultadoWebServices
{
    public int status { get; set; }
    public string message { get; set; }
    public string data { get; set; }
    public string datosws { get; set; }
    public string wsUrl { get; set; }
    public string wsIdTicketProceso { get; set; }
    public string wsTicket { get; set; }
    public string wsResponsable { get; set; }

    public string wsresponse { get; set; }
}
