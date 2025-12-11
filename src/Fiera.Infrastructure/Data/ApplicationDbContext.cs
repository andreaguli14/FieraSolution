using Fiera.Application.Interfaces;
using Fiera.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Fiera.Infrastructure.Data
{
  public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Padiglione> Padiglioni => Set<Padiglione>();
    public DbSet<Settore> Settori => Set<Settore>();
    public DbSet<CategoriaMerceologica> CategorieMerceologiche => Set<CategoriaMerceologica>();
    public DbSet<Stand> Stands => Set<Stand>();
    public DbSet<DeleteJob> DeleteJobs => Set<DeleteJob>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
      base.OnModelCreating(builder);

      builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

      builder.Entity<Padiglione>().HasQueryFilter(p => !p.IsDeleted);
      builder.Entity<Settore>().HasQueryFilter(s => !s.IsDeleted);
      builder.Entity<CategoriaMerceologica>().HasQueryFilter(c => !c.IsDeleted);
      builder.Entity<Stand>().HasQueryFilter(s => !s.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
      var entries = ChangeTracker.Entries<BaseEntity>();

      foreach (var entry in entries)
      {
        switch (entry.State)
        {
          case EntityState.Added:
            entry.Entity.CreatedAt = DateTime.UtcNow;

            if (entry.Entity.Id == Guid.Empty)
            {
              entry.Entity.Id = Guid.NewGuid();
            }
            break;

          case EntityState.Modified:
            entry.Entity.UpdatedAt = DateTime.UtcNow;
            break;
        }
      }

      return await base.SaveChangesAsync(cancellationToken);
    }
  }
}
