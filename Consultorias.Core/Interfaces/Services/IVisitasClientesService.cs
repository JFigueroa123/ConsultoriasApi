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
    public interface IVisitasClientesService
    {
        Task<PagedList<VisitasClientes>> GetVisitasCliente(VisitasClientesQueryFilters filter);
        Task<VisitasClientes> GetVisitasClienteById(long id);
        Task InsertVisitaCliente(VisitasClientes cliente);
        Task<bool> UpdateVisitaCliente(VisitasClientes cliente);
        Task<bool> DeleteVisitaCliente(long id);
    }
}
