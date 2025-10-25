using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Entities
{
    public class OpcionesMenuN2
    {
        public short id { get; set; }
        public string nombre { get; set; }
        public string url { get; set; }
        public DateTime fechaCreacion { get; set; }
        public short idMenuN1 { get; set; }
        public string? icono { get; set; }
    }
}
