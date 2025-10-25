using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Entities
{
    public class Usuarios
    {
        public int id { get; set; }
        public string nombreCompleto { get; set; }
        public string userName { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string telefono { get; set; }
        public DateTime fechaCreacion { get; set; }
        public DateTime fechaExpiracionPassword { get; set; }
        public bool activo { get; set; }
        public UsuariosRoles UsuarioRol{ get; set; }
    }
}
