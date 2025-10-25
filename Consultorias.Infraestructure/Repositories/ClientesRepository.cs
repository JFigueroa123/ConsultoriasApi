using Consultorias.Core.Entities;
using Consultorias.Core.Interfaces.Repositories;
using Consultorias.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.Repositories
{
    public class ClientesRepository : _BaseRepository<Clientes>, IClientesRepository
    {
        public ClientesRepository(AppDbContext context) : base(context) { }

        public IQueryable<Clientes> GetAllIncludes()
        {
            return _entities
                .AsQueryable();
        }

        public Task<Clientes> GetByIdIncludes(long Id)
        {
            return _entities.Where(o => o.id == Id).FirstOrDefaultAsync();
        }
    }
}
