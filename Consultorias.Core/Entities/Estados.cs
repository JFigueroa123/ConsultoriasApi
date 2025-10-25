using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Entities
{
    public class Estados
    {
        public byte id {  get; set; }   
        public string nombre { get; set; }
        public string tipo {  get; set; }
        public DateTime fechaCreacion { get; set; }
    }
}
