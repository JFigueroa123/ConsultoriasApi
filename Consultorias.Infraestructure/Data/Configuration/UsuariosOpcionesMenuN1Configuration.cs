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
    public class UsuariosOpcionesMenuN1Configuration : IEntityTypeConfiguration<UsuariosOpcionesMenuN1>
    {
        public void Configure(EntityTypeBuilder<UsuariosOpcionesMenuN1> builder)
        {
            builder.ToTable("UsuariosOpcionesMenuN1");

            builder.HasOne(d => d.opcionesMenuN1)
              .WithMany()
              .HasForeignKey(d => d.idMenuN1)
              .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
