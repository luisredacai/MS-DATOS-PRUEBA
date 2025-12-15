using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using domain.Entities;

public class ClientCrmSpDeleteDireccionCliente
{
    public const string NUM_MODELACIONES = "@NUM_MODELACIONES";
    public int? RCDI_COD_DIRECCION { get; set; }
    public static ClientCrmSpDeleteDireccionCliente FromRequest(ClientCrmDeleteDireccionCliente request)
    {
        return new ClientCrmSpDeleteDireccionCliente
        {
            RCDI_COD_DIRECCION = request.direccionId
        };
    }
}