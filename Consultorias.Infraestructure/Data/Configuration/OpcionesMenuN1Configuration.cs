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
    public class OpcionesMenuN1Configuration: IEntityTypeConfiguration<OpcionesMenuN1>
    {
        public void Configure(EntityTypeBuilder<OpcionesMenuN1> builder)
        {
            builder.ToTable("OpcionesMenuN1");

            builder.HasMany(e => e.OpcionesMenuN2)
                .WithOne()
                .HasForeignKey(d => d.idMenuN1)
               .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
