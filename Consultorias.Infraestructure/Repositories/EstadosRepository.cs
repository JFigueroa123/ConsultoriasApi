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
    public class EstadosRepository : _BaseRepository<Estados>, IEstadosRepository
    {

        public EstadosRepository(AppDbContext context) : base(context) { }

        public IQueryable<Estados> GetAllIncludes()
        {
            return _entities
                .AsQueryable();
        }


        public async Task<Estados> GetEstadoByName(string nombreEstado)
        {
            return await _entities
                .Where(e => e.nombre.ToUpper().Trim() == nombreEstado.ToUpper().Trim())
                .FirstOrDefaultAsync();
        }
    }
}
