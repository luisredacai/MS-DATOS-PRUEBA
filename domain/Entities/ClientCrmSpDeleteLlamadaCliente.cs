using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmSpDeleteLlamadaCliente
{
    public int? PEI_ROLI_COD_CLIENTE { get; set; }
    public int? PEI_ROLI_COD_LLAMADA { get; set; }
    public string? PEI_USUARIO_MOD { get; set; }

    public static ClientCrmSpDeleteLlamadaCliente FromRequest(ClientCrmDeleteLlamadaCliente request)
    {
        return new ClientCrmSpDeleteLlamadaCliente
        {
            PEI_ROLI_COD_CLIENTE = request.clienteId,
            PEI_ROLI_COD_LLAMADA = request.LlamadaId,
            PEI_USUARIO_MOD = request.UsuarioModificacion
        };
    }
}