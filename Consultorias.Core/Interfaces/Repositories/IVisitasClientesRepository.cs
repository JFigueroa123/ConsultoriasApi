using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IVisitasClientesRepository : IRepository<VisitasClientes>
    {
        IQueryable<VisitasClientes> GetAllIncludes();
        Task<VisitasClientes> GetByIdIncludes(long Id);
    }
}
