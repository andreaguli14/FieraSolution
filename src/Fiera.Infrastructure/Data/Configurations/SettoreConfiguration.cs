using Fiera.Domain.Entities;
using Fiera.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiera.Infrastructure.Data.Configurations
{
  public class SettoreConfiguration : IEntityTypeConfiguration<Settore>
  {
    public void Configure(EntityTypeBuilder<Settore> builder)
    {
      builder.ToTable("Settori");

      builder.HasKey(s => s.Id);

      builder.Property(s => s.Nome)
          .IsRequired()
          .HasMaxLength(200);

      builder.Property(s => s.Tipologia)
          .IsRequired()
          .HasConversion<int>();

      builder.Property(s => s.ImageUrl)
          .HasMaxLength(1000);

      builder.Property(s => s.Tags)
          .HasColumnType("jsonb");


      builder.Property(s => s.Stato)
          .IsRequired()
          .HasConversion<int>()
          .HasDefaultValue(Stato.Generato);

      builder.HasMany(s => s.Stands)
          .WithOne(st => st.Settore)
          .HasForeignKey(st => st.SettoreId)
          .OnDelete(DeleteBehavior.Restrict);

      builder.HasIndex(s => s.Nome);
    }
  }
}
