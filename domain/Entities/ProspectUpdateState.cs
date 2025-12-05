using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectUpdateState
{
    public int IdMasivoProspecto { get; set; }
    public int? IdEstado { get; set; }
    public int? UsuarioModificacion { get; set; }
    
}

