using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmSpDeleteReunionCliente
{
    public int? PEI_RORI_COD_CLIENTE { get; set; }
    public int? PEI_RORI_COD_REUNION { get; set; }
    public string? PEV_USUARIO_MOD { get; set; }

    public static ClientCrmSpDeleteReunionCliente FromRequest(ClientCrmDeleteReunionCliente request)
    {
        return new ClientCrmSpDeleteReunionCliente
        {
            PEI_RORI_COD_CLIENTE = request.clienteId,
            PEI_RORI_COD_REUNION = request.reunionId,
            PEV_USUARIO_MOD = request.UsuarioModificacion
        };
    }
}