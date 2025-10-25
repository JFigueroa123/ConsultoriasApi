using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.CustomEntities
{
    public class PaginationOptions
    {
        public int MaxPageSize { get; set; }
        public int DefaultPageSize { get; set; }
        public int DefaultPageNumber { get; set; }
    }
}
