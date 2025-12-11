using Fiera.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Infrastructure.Data.Configurations
{
  public class CategoriaMerceologicaConfiguration : IEntityTypeConfiguration<CategoriaMerceologica>
  {
    public void Configure(EntityTypeBuilder<CategoriaMerceologica> builder)
    {
      builder.ToTable("CategorieMerceologiche");

      builder.HasKey(c => c.Id);

      builder.Property(c => c.Nome)
          .IsRequired()
          .HasMaxLength(200);

      builder.Property(c => c.ImageUrl)
          .HasMaxLength(1000);

      builder.Property(s => s.Tags)
          .HasColumnType("jsonb");
    }
  }
}
