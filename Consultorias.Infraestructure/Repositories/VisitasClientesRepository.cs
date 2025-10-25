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
    public class VisitasClientesRepository : _BaseRepository<VisitasClientes>, IVisitasClientesRepository
    {
        public VisitasClientesRepository(AppDbContext context) : base(context) { }

        public IQueryable<VisitasClientes> GetAllIncludes()
        {
            return _entities
                .Include(o => o.usuario)
                .Include(o => o.cliente)
                .Include(o => o.estado)
                .AsQueryable();
        }

        public Task<VisitasClientes> GetByIdIncludes(long Id)
        {
            return _entities.Where(o => o.id == Id).FirstOrDefaultAsync();
        }
    }
}
