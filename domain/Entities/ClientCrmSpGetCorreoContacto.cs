namespace domain.Entities;
public class ClientCrmSpGetCorreoContacto
{
    public int? CORI_COD_CORREO { get; set; }
    public static ClientCrmSpGetCorreoContacto FromRequest(ClientCrmGetCorreoContacto request)
    {
        return new ClientCrmSpGetCorreoContacto
        {
            CORI_COD_CORREO = request.CorreoId
        };
    }
}
