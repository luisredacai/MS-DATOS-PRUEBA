using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmSpGetCorreoPorIdContacto
{
    public int? RCRI_COD_CONTACTO { get; set; }

    public static ClientCrmSpGetCorreoPorIdContacto FromRequest(ClientCrmGetCorreoPorIdContacto request)
    {
        return new ClientCrmSpGetCorreoPorIdContacto
        {
            RCRI_COD_CONTACTO = request.contactoId
        };
    }
}

