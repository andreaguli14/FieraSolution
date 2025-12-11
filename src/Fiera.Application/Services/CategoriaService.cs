using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Fiera.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Fiera.Application.Common.Helpers;

namespace Fiera.Application.Services
{
  public class CategoriaService : ICategoriaService
  {
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CategoriaService> _logger;
    private readonly IFileStorageService _fileStorage;

    public CategoriaService(
        IApplicationDbContext context,
        ILogger<CategoriaService> logger,
        IFileStorageService fileStorage)
    {
      _context = context;
      _logger = logger;
      _fileStorage = fileStorage;
    }

    public async Task<PagedResult<CategoriaDto>> GetAllAsync(int pageNumber, int pageSize, string? search)
    {
      var query = _context.CategorieMerceologiche
          .AsQueryable();

      if (!string.IsNullOrWhiteSpace(search))
      {
        query = query.Where(c => c.Nome.Contains(search));
      }

      var totalCount = await query.CountAsync();

      var categorie = await query
          .OrderBy(c => c.Nome)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .Select(c => new CategoriaDto
          {
            Id = c.Id,
            Nome = c.Nome,
            Descrizione = c.Descrizione,
            ImageUrl = c.ImageUrl,
            Tags = JsonHelper.ParseTags(c.Tags),
            IsHomepage = c.IsHomepage,
          })
          .ToListAsync();

      return new PagedResult<CategoriaDto>
      {
        Items = categorie,
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
      };
    }

    public async Task<CategoriaDto?> GetByIdAsync(Guid id)
    {
      var categoria = await _context.CategorieMerceologiche
          .FirstOrDefaultAsync(c => c.Id == id);

      if (categoria == null) return null;

      return new CategoriaDto
      {
        Id = categoria.Id,
        Nome = categoria.Nome,
        Descrizione = categoria.Descrizione,
        ImageUrl = categoria.ImageUrl,
        Tags = JsonHelper.ParseTags(categoria.Tags),
        IsHomepage = categoria.IsHomepage,
      };
    }

    public async Task<ApiResponse<CategoriaDto>> CreateAsync(CreateCategoriaDto dto, string userId)
    {
      try
      {
        string? imageUrl = null;
        if (dto.Immagine != null)
        {
          imageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "categorie");
        }

        var categoria = new CategoriaMerceologica
        {
          Nome = dto.Nome,
          Descrizione = dto.Descrizione,
          ImageUrl = imageUrl,
          Tags = JsonHelper.SerializeTags(dto.Tags),
          IsHomepage = dto.IsHomepage ?? false,
          CreatedBy = userId
        };

        _context.CategorieMerceologiche.Add(categoria);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Categoria {Id} created by {User}", categoria.Id, userId);

        return new ApiResponse<CategoriaDto>
        {
          Success = true,
          Data = await GetByIdAsync(categoria.Id),
          Message = "Categoria creata con successo"
        };
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error creating categoria");
        return new ApiResponse<CategoriaDto>
        {
          Success = false,
          Message = "Errore durante la creazione della categoria"
        };
      }
    }

    public async Task<ApiResponse<CategoriaDto>> UpdateAsync(Guid id, UpdateCategoriaDto dto, string userId)
    {
      try
      {
        var categoria = await _context.CategorieMerceologiche.FindAsync(id);
        if (categoria == null)
        {
          return new ApiResponse<CategoriaDto>
          {
            Success = false,
            Message = "Categoria non trovata"
          };
        }
        
        if (!string.IsNullOrEmpty(categoria.ImageUrl))
        {
          await _fileStorage.DeleteFileAsync(categoria.ImageUrl);
        }

        if (dto.Immagine != null)
          categoria.ImageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "categorie");
        else
          categoria.ImageUrl = null;

        categoria.Nome = dto.Nome;
        categoria.Descrizione = dto.Descrizione;
        categoria.Tags = JsonHelper.SerializeTags(dto.Tags);
        categoria.IsHomepage = dto.IsHomepage ?? false;
        categoria.UpdatedBy = userId;

        _logger.LogInformation("Categoria {Id} updated by {User}", id, userId);

        await _context.SaveChangesAsync();

        return new ApiResponse<CategoriaDto>
        {
          Success = true,
          Data = await GetByIdAsync(id),
          Message = "Categoria aggiornata con successo"
        };
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error updating categoria {Id}", id);
        return new ApiResponse<CategoriaDto>
        {
          Success = false,
          Message = "Errore durante l'aggiornamento della categoria"
        };
      }
    }

  }

}
