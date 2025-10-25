using Consultorias.Core.CustomEntities;
using Consultorias.Core.Entities;
using Consultorias.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Services
{
    public interface IOpcionesMenuN1Service
    {
        Task<PagedList<OpcionesMenuN1>> GetOpcionesMenuN1(OpcionesMenuN1QueryFilters filter);
    }
}
