using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        void Dispose();
        void SaveChanges();
        Task SaveChangeAsync();
        void BeginTransaction();
        void CommitTransaction();
        void RollbackTransaction();
        DbTransaction transaccion { get; }
        IUsuariosRepository UsuariosRepository { get; }
        IClientesRepository ClientesRepository { get; }
        IOpcionesMenuN1Respository OpcionesMenuN1Respository { get; }
        IUsuariosOpcionesMenuN1Repository UsuariosOpcionesMenuN1Repository { get; }
        IRolesRepository RolesRepository { get; }
        IVisitasClientesRepository VisitasClientesRepository { get; }
        IEstadosRepository EstadosRepository { get; }
    }
}
