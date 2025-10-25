using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IOpcionesMenuN1Respository : IRepository<OpcionesMenuN1>
    {
        IQueryable<OpcionesMenuN1> GetAllIncludes();
    }
}
