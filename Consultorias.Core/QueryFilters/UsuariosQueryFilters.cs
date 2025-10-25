using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.QueryFilters
{
    public class UsuariosQueryFilters
    {
        public byte idRol { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
    }
}
