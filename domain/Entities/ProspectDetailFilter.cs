using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class ProspectDetailFilter
{
    public int? IdCargaMasivaProspecto { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

