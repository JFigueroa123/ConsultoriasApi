using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Dtos.Responses
{
    public class RolesResponseDto
    {
        public byte id { get; set; }
        public string nombre { get; set; }
        public DateTime fechaCreacion { get; set; }
        public bool activo { get; set; }
        public List<RolesOpcionesMenu> RolOpcionesMenu { get; set; }

    }
}
