using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Entities
{
    public class RolesOpcionesMenu
    {
        public int id { get; set; }
        public byte idRol { get; set; }
        public short idOpcionMenuN1 { get; set; }
        public DateTime? fechaCreacion { get; set; }
        public Roles Rol {  get; set; }
        public OpcionesMenuN1 OpcionMenuN1 { get; set; }
    }
}
