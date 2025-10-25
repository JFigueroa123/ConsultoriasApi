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
    public class UsuariosOpcionesMenuN1Repository : _BaseRepository<UsuariosOpcionesMenuN1>, IUsuariosOpcionesMenuN1Repository
    {
        public UsuariosOpcionesMenuN1Repository(AppDbContext context) : base(context) { }

        public IQueryable<UsuariosOpcionesMenuN1> GetAllIncludes()
        {
            return _entities
                .AsQueryable();
        }

        public IQueryable<UsuariosOpcionesMenuN1> GetAllIncludesByIdUsuario(int idUsuario)
        {
            return _entities
                .Where(e => e.idUsuario == idUsuario)
                .Include(e => e.opcionesMenuN1)
                .AsQueryable();
        }

    }
}
