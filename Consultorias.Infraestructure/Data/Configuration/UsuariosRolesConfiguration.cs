using Consultorias.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.Data.Configuration
{
    public class UsuariosRolesConfiguration : IEntityTypeConfiguration<UsuariosRoles>
    {
        public void Configure(EntityTypeBuilder<UsuariosRoles> builder)
        {
            builder.ToTable("UsuariosRoles");

            builder.HasOne(e => e.Rol)
                .WithMany()
                .HasForeignKey(e => e.idRol)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
