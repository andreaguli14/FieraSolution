using Fiera.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Fiera.Application.Services
{
  public class DeleteService : IDeleteService
  {
    private readonly IApplicationDbContext _context;
    private readonly ILogger<DeleteService> _logger;

    public DeleteService(
        IApplicationDbContext context,
        ILogger<DeleteService> logger)
    {
      _context = context;
      _logger = logger;
    }

    public async Task DeletePadiglioneAsync(Guid id, string userId)
    {
      _logger.LogInformation("Executing delete for Padiglione {Id}", id);

      var padiglione = await _context.Padiglioni
          .IgnoreQueryFilters()
          .Include(p => p.Stands)
          .FirstOrDefaultAsync(p => p.Id == id);

      if (padiglione == null)
      {
        throw new InvalidOperationException($"Padiglione {id} non trovato");
      }

      padiglione.IsDeleted = true;
      padiglione.DeletedAt = DateTime.UtcNow;
      padiglione.DeletedBy = userId;

      foreach (var stand in padiglione.Stands)
      {
        stand.IsDeleted = true;
        stand.DeletedAt = DateTime.UtcNow;
        stand.DeletedBy = userId;
      }

      await _context.SaveChangesAsync();

      _logger.LogInformation("Padiglione {Id} and {Count} stands deleted successfully",
          id, padiglione.Stands.Count);
    }

    public async Task DeleteSettoreAsync(Guid id, string userId)
    {
      _logger.LogInformation("Executing delete for Settore {Id}", id);

      var settore = await _context.Settori
          .IgnoreQueryFilters()
          .Include(s => s.Stands)
          .FirstOrDefaultAsync(s => s.Id == id);

      if (settore == null)
      {
        throw new InvalidOperationException($"Settore {id} non trovato");
      }

      settore.IsDeleted = true;
      settore.DeletedAt = DateTime.UtcNow;
      settore.DeletedBy = userId;

      foreach (var stand in settore.Stands)
      {
        stand.IsDeleted = true;
        stand.DeletedAt = DateTime.UtcNow;
        stand.DeletedBy = userId;
      }

      await _context.SaveChangesAsync();

      _logger.LogInformation("Settore {Id} and {Count} stands deleted successfully",
          id, settore.Stands.Count);
    }

    public async Task DeleteCategoriaAsync(Guid id, string userId)
    {
      _logger.LogInformation("Executing delete for Categoria {Id}", id);

      var categoria = await _context.CategorieMerceologiche
          .IgnoreQueryFilters()
          .FirstOrDefaultAsync(c => c.Id == id);

      if (categoria == null)
      {
        throw new InvalidOperationException($"Categoria {id} non trovata");
      }

      categoria.IsDeleted = true;
      categoria.DeletedAt = DateTime.UtcNow;
      categoria.DeletedBy = userId;

      await _context.SaveChangesAsync();

      _logger.LogInformation("Categoria {Id} deleted successfully", id);
    }

    public async Task DeleteStandAsync(Guid id, string userId)
    {
      _logger.LogInformation("Executing delete for Stand {Id}", id);

      var stand = await _context.Stands
          .IgnoreQueryFilters()
          .FirstOrDefaultAsync(s => s.Id == id);

      if (stand == null)
      {
        throw new InvalidOperationException($"Stand {id} non trovato");
      }

      stand.IsDeleted = true;
      stand.DeletedAt = DateTime.UtcNow;
      stand.DeletedBy = userId;

      await _context.SaveChangesAsync();

      _logger.LogInformation("Stand {Id} deleted successfully", id);
    }
  }
}