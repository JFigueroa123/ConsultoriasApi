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
    public interface IClientesService
    {
        Task<PagedList<Clientes>> GetClientes(ClientesQueryFilters filter);
        Task InsertCliente(Clientes cliente);
        Task<bool> UpdateCliente(Clientes cliente);
        Task<bool> DeleteCliente(long id);
    }
}
