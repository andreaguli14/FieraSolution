using Fiera.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface IApplicationDbContext
  {
    DbSet<Padiglione> Padiglioni { get; }
    DbSet<Settore> Settori { get; }
    DbSet<CategoriaMerceologica> CategorieMerceologiche { get; }
    DbSet<Stand> Stands { get; }
    DbSet<DeleteJob> DeleteJobs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
  }
}
