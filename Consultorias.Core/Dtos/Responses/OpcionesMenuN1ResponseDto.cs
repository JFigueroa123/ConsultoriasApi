using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Dtos.Responses
{
    public class OpcionesMenuN1ResponseDto
    {
        public short id { get; set; }
        public string nombre { get; set; }
        public string url { get; set; }
        public DateTime fechaCreacion { get; set; }
        public string? icono { get; set; }
        public byte? numeroOrden { get; set; }

    }
}
