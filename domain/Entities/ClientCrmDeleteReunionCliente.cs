using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmDeleteReunionCliente
{
    public int? clienteId { get; set; }
    public int? reunionId { get; set; }
    public string? UsuarioModificacion { get; set; }

}