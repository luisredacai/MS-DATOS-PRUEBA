using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmSpDeleteCorreoContacto
{
    public int? PEI_CORI_COD_CORREO { get; set; }
    public string? PEI_USU_ACTUALIZACION { get; set; }
    public int? RCEI_COD_CONTACTO { get; set; }

    public static ClientCrmSpDeleteCorreoContacto FromRequest(ClientCrmDeleteCorreoContacto request)
    {
        return new ClientCrmSpDeleteCorreoContacto
        {
            PEI_CORI_COD_CORREO = request.CorreoId,
            PEI_USU_ACTUALIZACION = request.UsuarioActualiza,
            RCEI_COD_CONTACTO = request.ContactoId
        };
    }
}