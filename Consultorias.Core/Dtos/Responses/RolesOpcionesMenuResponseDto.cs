using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Dtos.Responses
{
    public class RolesOpcionesMenuResponseDto
    {
        public int id { get; set; }
        public byte idRol { get; set; }
        public short idOpcionMenuN1 { get; set; }
        public DateTime? fechaCreacion { get; set; }
        //public List<OpcionesMenuN1> OpcionesMenuN1 { get; set; }

    }
}

