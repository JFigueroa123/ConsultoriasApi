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
    public interface IUsuariosService
    {
        Task<PagedList<Usuarios>> GetUsuarios(UsuariosQueryFilters filter);
        Task<PagedList<Usuarios>> GetTecnicos(UsuariosQueryFilters filter);
        Task<Usuarios> GetUsuariosById(int idUsuario);
        Task InsertUsuario(Usuarios usuario);
        Task<bool> UpdateUsuario(Usuarios usuario);
        Task<bool> DeleteUsuario(int id);
        Task<Usuarios> GetUsuarioByUserName(string username);
    }
}
