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
  public class DeleteJobConfiguration : IEntityTypeConfiguration<DeleteJob>
  {
    public void Configure(EntityTypeBuilder<DeleteJob> builder)
    {
      builder.ToTable("DeleteJobs");

      builder.HasKey(d => d.Id);

      builder.Property(d => d.EntityType)
          .IsRequired()
          .HasMaxLength(100);

      builder.Property(d => d.EntityName)
          .IsRequired()
          .HasMaxLength(200);

      builder.Property(d => d.Status)
          .IsRequired()
          .HasConversion<int>();

      builder.HasIndex(d => d.HangfireJobId);
      builder.HasIndex(d => d.Status);
    }
  }
}
