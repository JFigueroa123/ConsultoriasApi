using Consultorias.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public  DbSet<Usuarios> usuarios { get; set; }
        public DbSet<Clientes> clientes { get; set; }
        public DbSet<OpcionesMenuN1> opcionesMenuN1 { get; set; }
        public DbSet<OpcionesMenuN2> opcionesMenuN2 { get; set; }
        public DbSet<UsuariosOpcionesMenuN1> usuariosOpcionesMenuN1 { get; set; }
        public DbSet<RolesOpcionesMenu> rolesOpcionesMenu { get; set; }
        public DbSet<Roles> roles { get; set; }
        public DbSet<UsuariosRoles> usuariosRoles { get; set; }
        public DbSet<VisitasClientes> visitasClientes { get; set; }
        public DbSet<Estados> estados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplica todas las configuraciones que implementen IEntityTypeConfiguration<T>
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
