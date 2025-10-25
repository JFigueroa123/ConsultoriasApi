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
    public class OpcionesMenuN1Repository : _BaseRepository<OpcionesMenuN1>, IOpcionesMenuN1Respository
    {
        public OpcionesMenuN1Repository(AppDbContext context) : base(context) { }

        public IQueryable<OpcionesMenuN1> GetAllIncludes()
        {
            return _entities
                .AsQueryable();
        }
    }
}
