using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IUsuariosRepository: IRepository<Usuarios>
    {
        Task<Usuarios> GetUsuarioByUserName(string username);
        Task<Usuarios> GetByIdIncludes(int Id);
        IQueryable<Usuarios> GetAllIncludes();
        IQueryable<Usuarios> GetAllIncludesTecnicos(byte idRol);

    }
}
