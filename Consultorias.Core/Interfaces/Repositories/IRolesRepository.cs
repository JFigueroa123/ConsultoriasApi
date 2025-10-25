using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public  interface IRolesRepository: IRepository<Roles>
    {
        Task<Roles> GetByRolName(string nombreRol);
    }
}
