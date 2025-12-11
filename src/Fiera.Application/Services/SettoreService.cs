using Fiera.Application.Common.Helpers;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Fiera.Domain.Entities;
using Fiera.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Fiera.Application.Services;

public class SettoreService : ISettoreService
{
  private readonly IApplicationDbContext _context;
  private readonly ILogger<SettoreService> _logger;
  private readonly IFileStorageService _fileStorage;

  public SettoreService(
      IApplicationDbContext context,
      ILogger<SettoreService> logger,
      IFileStorageService fileStorage)
  {
    _context = context;
    _logger = logger;
    _fileStorage = fileStorage;
  }

  public async Task<PagedResult<SettoreDto>> GetAllAsync(
      int pageNumber,
      int pageSize,
      string? search)
  {
    var query = _context.Settori
      .Include(x => x.Stands)
      .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
      query = query.Where(s => s.Nome.Contains(search));
    }

    var totalCount = await query.CountAsync();

    var settori = await query
        .OrderByDescending(s => s.CreatedAt)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(s => new SettoreDto
        {
          Id = s.Id,
          Nome = s.Nome,
          Tipologia = s.Tipologia,
          DescrizioneBreve = s.DescrizioneBreve,
          ImageUrl = s.ImageUrl,
          IsHomepage = s.IsHomepage,
          Stato = s.Stato,
          Tags = JsonHelper.ParseTags(s.Tags),
          NumeroStands = s.Stands.Count,
          UltimaModifica = s.UpdatedAt.ToString(),
          UtenteModifica = s.UpdatedBy,
        })
        .ToListAsync();

    return new PagedResult<SettoreDto>
    {
      Items = settori,
      TotalCount = totalCount,
      PageNumber = pageNumber,
      PageSize = pageSize
    };
  }

  public async Task<SettoreDto?> GetByIdAsync(Guid id)
  {
    var settore = await _context.Settori
        .Include(s => s.Stands)
        .FirstOrDefaultAsync(s => s.Id == id);

    if (settore == null)
      return null;

    return new SettoreDto
    {
      Id = settore.Id,
      Nome = settore.Nome,
      Tipologia = settore.Tipologia,
      DescrizioneBreve = settore.DescrizioneBreve,
      ImageUrl = settore.ImageUrl,
      IsHomepage = settore.IsHomepage,
      Stato = settore.Stato,
      Tags = JsonHelper.ParseTags(settore.Tags),
      NumeroStands = settore.Stands.Count,
      UltimaModifica = settore.UpdatedAt.ToString(),
      UtenteModifica = settore.UpdatedBy,

    };
  }

  public async Task<ApiResponse<SettoreDto>> CreateAsync(CreateSettoreDto dto, string userId)
  {
    try
    {
      string? imageUrl = null;
      if (dto.Immagine != null)
      {
        imageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "settori");
      }

      var settore = new Settore
      {
        Nome = dto.Nome,
        Tipologia = dto.Tipologia,
        DescrizioneBreve = dto.DescrizioneBreve,
        ImageUrl = imageUrl,
        Stato = dto.Stato ?? Stato.Generato,
        Tags = JsonHelper.SerializeTags(dto.Tags),
        IsHomepage = dto.IsHomepage ?? false,
        CreatedBy = userId
      };

      _context.Settori.Add(settore);
      await _context.SaveChangesAsync();

      _logger.LogInformation("Settore {Id} created by {User}", settore.Id, userId);

      return new ApiResponse<SettoreDto>
      {
        Success = true,
        Data = await GetByIdAsync(settore.Id),
        Message = "Settore creato con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error creating settore");
      return new ApiResponse<SettoreDto>
      {
        Success = false,
        Message = "Errore durante la creazione del settore"
      };
    }
  }

  public async Task<ApiResponse<SettoreDto>> UpdateAsync(Guid id, UpdateSettoreDto dto, string userId)
  {
    try
    {
      var settore = await _context.Settori.FindAsync(id);
      if (settore == null)
      {
        return new ApiResponse<SettoreDto>
        {
          Success = false,
          Message = "Settore non trovato"
        };
      }

      if (!string.IsNullOrEmpty(settore.ImageUrl))
      {
        await _fileStorage.DeleteFileAsync(settore.ImageUrl);
      }

      if (dto.Immagine != null)
        settore.ImageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "settori");
      else
        settore.ImageUrl = null;

      settore.Nome = dto.Nome;
      settore.Tipologia = dto.Tipologia;
      settore.DescrizioneBreve = dto.DescrizioneBreve;
      settore.Stato = dto.Stato ?? Stato.Generato;
      settore.Tags = JsonHelper.SerializeTags(dto.Tags);
      settore.IsHomepage = dto.IsHomepage ?? false;
      settore.UpdatedBy = userId;

      await _context.SaveChangesAsync();

      _logger.LogInformation("Settore {Id} updated by {User}", id, userId);

      return new ApiResponse<SettoreDto>
      {
        Success = true,
        Data = await GetByIdAsync(id),
        Message = "Settore aggiornato con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error updating settore {Id}", id);
      return new ApiResponse<SettoreDto>
      {
        Success = false,
        Message = "Errore durante l'aggiornamento del settore"
      };
    }
  }

}
