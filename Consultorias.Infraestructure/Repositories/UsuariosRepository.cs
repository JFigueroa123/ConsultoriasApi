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
    public class UsuariosRepository : _BaseRepository<Usuarios>, IUsuariosRepository
    {
        public UsuariosRepository(AppDbContext context) : base(context) { }

        public async Task<Usuarios> GetUsuarioByUserName(string username)
        {
            return await _entities.FirstOrDefaultAsync(x => x.userName.Equals(username));
        }

        public async Task<Usuarios> GetByIdIncludes(int Id)
        {
            return await _entities
                .Where(e => e.id == Id)
                .Include(e => e.UsuarioRol).ThenInclude(e => e.Rol).ThenInclude(e => e.RolOpcionesMenu).ThenInclude(e => e.OpcionMenuN1).ThenInclude( e => e.OpcionesMenuN2)
                .FirstOrDefaultAsync();
        }

        public IQueryable<Usuarios> GetAllIncludes()
        {
            return _entities
                .Include(e => e.UsuarioRol).ThenInclude(e => e.Rol)
                .AsQueryable();
        }

        public IQueryable<Usuarios> GetAllIncludesTecnicos(byte idRol)
        {
            return _entities
                .Where(e => e.UsuarioRol.Rol.id == idRol)
                .Include(e => e.UsuarioRol).ThenInclude(e => e.Rol)
                .AsQueryable();
        }
    }
}
