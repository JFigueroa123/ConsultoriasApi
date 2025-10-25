using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Dtos.Request
{
    public class ClientesRequestDto
    {
        public long id { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string telefono { get; set; }
        public string? email { get; set; }
        public string? numeroDoc { get; set; }
        public string direccion { get; set; }
        public DateTime fechaCreacion { get; set; }
        public decimal? longitud { get; set; }
        public decimal? latitud { get; set; }

        public bool activo { get; set; }

    }
}
