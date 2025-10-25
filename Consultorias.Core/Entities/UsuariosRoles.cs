using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Entities
{
    public class UsuariosRoles
    {
        public int id { get; set; }
        public int? idUsuario { get; set; }
        public byte idRol { get; set; }
        public DateTime fechaCreacion { get; set; }
        public Roles Rol { get; set; }

    }
}
