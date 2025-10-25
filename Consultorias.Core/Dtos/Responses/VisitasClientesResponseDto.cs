using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Dtos.Responses
{
    public class VisitasClientesResponseDto
    {
        public long id { get; set; }
        public long idCliente { get; set; }
        public int idTecnico { get; set; }
        public DateTime fechaVisita { get; set; }
        public string observaciones { get; set; }
        public byte idEstado { get; set; }
        public DateTime? fechaHoraLlegada { get; set; }
        public DateTime? fechaHoraSalida { get; set; }

        public Clientes cliente { get; set; }
        public Usuarios usuario { get; set; }
        public Estados estado { get; set; }


    }
}
