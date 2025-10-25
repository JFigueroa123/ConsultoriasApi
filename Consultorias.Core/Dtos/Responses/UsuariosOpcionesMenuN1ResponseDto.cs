using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Dtos.Responses
{
    public class UsuariosOpcionesMenuN1ResponseDto
    {
        public int id { get; set; }
        public int idUsuario { get; set; }
        public short idMenuN1 { get; set; }
        public DateTime fechaCreacion { get; set; }
        public OpcionesMenuN1 opcionesMenuN1 { get; set; }
    }
}
