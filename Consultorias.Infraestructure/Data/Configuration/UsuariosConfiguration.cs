using Consultorias.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.Data.Configuration
{
    public class UsuariosConfiguration:IEntityTypeConfiguration<Usuarios>
    {
        public void Configure(EntityTypeBuilder<Usuarios> builder)
        {
            builder.ToTable("Usuarios");

            builder.HasOne(d => d.UsuarioRol)
              .WithOne()
              .HasForeignKey<UsuariosRoles>(d => d.idUsuario)
              .OnDelete(DeleteBehavior.ClientSetNull);



        }
    }
}
