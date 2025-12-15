using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmGuardarClientePorUsuario
{
    public int? IdAsignarCliente { get; set; }
    public int? ClienteId { get; set; }
    public int? UsuarioDe { get; set; }
    public int? UsuarioA { get; set; } 
    public int? TipoUsuarioId { get; set; }
    public string? UsuarioSession { get; set; }
}