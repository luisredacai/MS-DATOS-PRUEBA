using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmDeleteLlamadaCliente
{
    public int? clienteId { get; set; }
    public int? LlamadaId { get; set; }
    public string? UsuarioModificacion { get; set; }

}