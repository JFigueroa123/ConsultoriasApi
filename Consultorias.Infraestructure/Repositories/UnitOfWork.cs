using Consultorias.Core.Entities;
using Consultorias.Core.Exceptions;
using Consultorias.Core.Interfaces.Repositories;
using Consultorias.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private DbTransaction _transaccion;

        private readonly IUsuariosRepository _usuariosRepository = null;
        private readonly IClientesRepository _clientesRepository = null;
        private readonly IOpcionesMenuN1Respository _opcionesMenuN1Respository = null;
        private readonly IUsuariosOpcionesMenuN1Repository _usuariosOpcionesMenuN1Repository = null;
        private readonly IRolesRepository _rolesRepository = null;
        private readonly IVisitasClientesRepository _visitasClientesRepository = null;
        private readonly IEstadosRepository _estadosRepository = null;

        public IUsuariosRepository UsuariosRepository => _usuariosRepository ?? new UsuariosRepository(_context);
        public IClientesRepository ClientesRepository => _clientesRepository ?? new ClientesRepository(_context);
        public IOpcionesMenuN1Respository OpcionesMenuN1Respository => _opcionesMenuN1Respository ?? new OpcionesMenuN1Repository(_context);
        public IUsuariosOpcionesMenuN1Repository UsuariosOpcionesMenuN1Repository => _usuariosOpcionesMenuN1Repository ?? new UsuariosOpcionesMenuN1Repository(_context);
        public IRolesRepository RolesRepository => _rolesRepository ?? new RolesRepository(_context);
        public IVisitasClientesRepository VisitasClientesRepository => _visitasClientesRepository ?? new VisitasClientesRepository(_context);
        public IEstadosRepository EstadosRepository => _estadosRepository ?? new EstadosRepository(_context);


        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public DbContext DbContext { get { return _context; } }

        //Se puede obtener la transaccion para compartirla en otros contextos, siempre y cuando SaveChangues(trues) se ejecutara en true
        public DbTransaction transaccion { get { return _transaccion; } }


        public void Dispose()
        {
            if (_context != null)
            {
                _context.Dispose();
            }
        }

        public void SaveChanges()
        {
            try
            {
                _context.SaveChanges();

            }
            catch (Exception msjError)
            {
                if (_transaccion != null)
                {
                    _transaccion.Rollback();
                    _transaccion = null;
                }
                throw new AppException("DbError : " + msjError.Message);
            }
        }

        public async Task SaveChangeAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception msjError)
            {
                if (_transaccion != null)
                {
                    _transaccion.Rollback();
                    _transaccion = null;
                }
                throw new AppException("DbError : " + msjError.Message + System.Environment.NewLine + " -> Detalle:" + msjError.InnerException.Message);
            }
        }

        public void BeginTransaction()
        {
            var tran = _context.Database.CurrentTransaction;
            if (tran != null)
                tran.Dispose();

            _transaccion = _context.Database.BeginTransaction().GetDbTransaction();
        }

        public void CommitTransaction()
        {
            if(_transaccion ==null)
                throw new AppException("DbError : no hay ninguna transaccion iniciada" );

            try
            {
                _transaccion.Commit();
                //agregando dispose
                _transaccion.Dispose();

                _transaccion = null;
                
            }
            catch (Exception msjError)
            {
                _transaccion.Rollback();
                _transaccion = null;
                throw new AppException("DbError : " + msjError.Message);
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                if (_transaccion != null)
                    _transaccion.Rollback();

                _transaccion = null;

            }
            catch (Exception msjError)
            {
                _transaccion = null;
                throw new AppException("DbError : " + msjError.Message);
            }
        }

        public void CancelChanges()
        {
            var changedEntries = _context.ChangeTracker.Entries()
                .Where(x => x.State != EntityState.Unchanged).ToList();

            foreach (var entry in changedEntries)
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                        entry.CurrentValues.SetValues(entry.OriginalValues);
                        entry.State = EntityState.Unchanged;
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Unchanged;
                        break;
                }
            }
        }

    }


}
