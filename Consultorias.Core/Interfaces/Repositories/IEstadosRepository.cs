using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IEstadosRepository : IRepository<Estados>
    {
        IQueryable<Estados> GetAllIncludes();
        Task<Estados> GetEstadoByName(string nombre);
    }
}
