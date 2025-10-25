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
    // Podriamos utilizar en lugar de class una baseentity
    public class _BaseRepository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        protected readonly DbSet<T> _entities;

        public _BaseRepository(AppDbContext context)
        {
            _context = context;
            _entities = context.Set<T>();
        }
        public DbContext DbContext { get { return _context; } }
        public DbSet<T> Entities { get { return _entities; } }

        public IQueryable<T> GetAll()
        {
            return _entities.AsQueryable();
        }

        public async Task<T> GetByID(object id)
        {
            return await _entities.FindAsync(id);
        }
        public virtual async Task Add(T entity)
        {
            await _entities.AddAsync(entity);
        }
        public virtual void Update(T entity)
        {
            _entities.Update(entity);
        }
        public virtual async Task Delete(object id)
        {
            T entity = await GetByID(id);
            _entities.Remove(entity);
        }

        //Utilice esta opcion cuando ya se tiene el objeto entity, para evitar realizar una busqueda adicional
        public virtual void Delete(T entity)
        {
            _entities.Remove(entity);
        }

    }
}
