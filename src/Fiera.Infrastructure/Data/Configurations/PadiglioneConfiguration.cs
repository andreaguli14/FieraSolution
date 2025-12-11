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
  public class PadiglioneConfiguration : IEntityTypeConfiguration<Padiglione>
  {
    public void Configure(EntityTypeBuilder<Padiglione> builder)
    {
      builder.ToTable("Padiglioni");

      builder.HasKey(p => p.Id);

      builder.Property(p => p.Nome)
          .IsRequired()
          .HasMaxLength(200);

      builder.Property(p => p.Area)
          .HasMaxLength(500);

      builder.Property(p => p.PoweredBy)
          .HasMaxLength(200);

      builder.Property(p => p.ImageUrl)
          .HasMaxLength(1000);

      builder.Property(p => p.Tags)
          .HasColumnType("jsonb");

      builder.HasMany(s => s.Stands)
          .WithOne(p => p.Padiglione)
          .HasForeignKey(p => p.PadiglioneId)
          .OnDelete(DeleteBehavior.Restrict);

      builder.HasIndex(p => p.Nome);
    }
  }
}
