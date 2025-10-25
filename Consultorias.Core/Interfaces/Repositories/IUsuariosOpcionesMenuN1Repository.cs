using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IUsuariosOpcionesMenuN1Repository: IRepository<UsuariosOpcionesMenuN1>
    {
        IQueryable<UsuariosOpcionesMenuN1> GetAllIncludes();
        IQueryable<UsuariosOpcionesMenuN1> GetAllIncludesByIdUsuario(int idUsuario);
    }
}
