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
    public interface IUsuariosOpcionesMenuN1Service
    {
        Task<PagedList<UsuariosOpcionesMenuN1>> GetUsuariosOpcionesMenuN1(UsuariosOpcionesMenuN1QueryFilters filter);
        Task<IEnumerable<UsuariosOpcionesMenuN1>> GetUsuariosOpcionesMenuN1ByIdUsuario(int idUsuario);
    }
}
