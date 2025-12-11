using Fiera.Domain.Entities;
using Fiera.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Fiera.Infrastructure.Data.Configurations
{
  public class StandConfiguration : IEntityTypeConfiguration<Stand>
  {
    public void Configure(EntityTypeBuilder<Stand> builder)
    {
      builder.ToTable("Stands");

      builder.HasKey(s => s.Id);

      builder.Property(s => s.Nome)
          .IsRequired()
          .HasMaxLength(200);

      builder.Property(s => s.Dimensioni)
          .IsRequired()
          .HasMaxLength(50);

      builder.Property(s => s.AssegnatoA)
          .HasMaxLength(300);

      builder.Property(s => s.ImageUrl)
          .HasMaxLength(1000);

      builder.Property(s => s.Tags)
          .HasColumnType("jsonb");

      builder.Property(s => s.Stato)
          .IsRequired()
          .HasConversion<int>()
          .HasDefaultValue(Stato.Generato);

      builder.HasIndex(s => s.PadiglioneId);
      builder.HasIndex(s => s.SettoreId);
    }
  }
}
