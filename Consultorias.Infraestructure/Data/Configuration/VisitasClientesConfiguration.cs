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
    public class VisitasClientesConfiguration : IEntityTypeConfiguration<VisitasClientes>
    {
        public void Configure(EntityTypeBuilder<VisitasClientes> builder)
        {
            builder.ToTable("VisitasClientes");

            builder.HasOne(o => o.usuario)
              .WithMany()
              .HasForeignKey(d => d.idTecnico)
              .OnDelete(DeleteBehavior.ClientSetNull);

            builder.HasOne(o => o.cliente)
               .WithMany()
               .HasForeignKey(d => d.idCliente)
               .OnDelete(DeleteBehavior.ClientSetNull);


            builder.HasOne(o => o.estado)
               .WithMany()
               .HasForeignKey(d => d.idEstado)
               .OnDelete(DeleteBehavior.ClientSetNull);

        }
    }
}
