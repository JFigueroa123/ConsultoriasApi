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
    public class RolesOpcionesMenuConfiguration : IEntityTypeConfiguration<RolesOpcionesMenu>
    {
        public void Configure(EntityTypeBuilder<RolesOpcionesMenu> builder)
        {
            builder.ToTable("RolesOpcionesMenu");

            builder.HasOne(x => x.Rol)
             .WithMany(r => r.RolOpcionesMenu)
             .HasForeignKey(x => x.idRol)      // 👈 AQUÍ decimos explícitamente la FK
             .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.OpcionMenuN1)
               .WithMany()
               .HasForeignKey(x => x.idOpcionMenuN1)      // 👈 AQUÍ decimos explícitamente la FK
               .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
