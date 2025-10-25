using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IRepository<T> where T : class
    {
        //IEnumerable<T> GetAll();
        Task<T> GetByID(object id);
        Task Add(T entity);
        void Update(T entity);
        Task Delete(object id);
        void Delete(T entity);
    }
}
