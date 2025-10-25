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
    class RolesRepository : _BaseRepository<Roles>, IRolesRepository
    {
        public RolesRepository(AppDbContext context) : base(context) { }

        //public IQueryable<Roles> GetByRolName(string nommbreRol)
        //{
        //    return _entities
        //        .Where(e => e.nombre.ToUpper().Trim() == nommbreRol.ToUpper().Trim())
        //        .FirstOrDefaultAsync();
        //}

        public async Task<Roles> GetByRolName(string nommbreRol)
        {
            return await _entities
                .Where(e => e.nombre.ToUpper().Trim() == nommbreRol.ToUpper().Trim())
                .FirstOrDefaultAsync();
        }
    }
}
