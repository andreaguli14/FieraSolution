using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Fiera.Domain.Entities;
using Fiera.Application.Common.Helpers;

namespace Fiera.Application.Services;

public class PadiglioneService : IPadiglioneService
{
  private readonly IApplicationDbContext _context;
  private readonly ILogger<PadiglioneService> _logger;
  private readonly IFileStorageService _fileStorage;

  public PadiglioneService(
      IApplicationDbContext context,
      ILogger<PadiglioneService> logger,
      IFileStorageService fileStorage
       )
  {
    _context = context;
    _logger = logger;
    _fileStorage = fileStorage;
  }

  public async Task<PagedResult<PadiglioneDto>> GetAllAsync(
      int pageNumber,
      int pageSize,
      string? search
    )
  {
    var query = _context.Padiglioni
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
      query = query.Where(p =>
          p.Nome.Contains(search) ||
          (p.Area != null && p.Area.Contains(search)) ||
          (p.PoweredBy != null && p.PoweredBy.Contains(search)));
    }

    var totalCount = await query.CountAsync();

    var padiglioni = await query
        .OrderByDescending(p => p.CreatedAt)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(p => new PadiglioneDto
        {
          Id = p.Id,
          Nome = p.Nome,
          Area = p.Area,
          PoweredBy = p.PoweredBy,
          Descrizione = p.Descrizione,
          ImageUrl = p.ImageUrl,
          Tags = JsonHelper.ParseTags(p.Tags),
        })
        .ToListAsync();

    return new PagedResult<PadiglioneDto>
    {
      Items = padiglioni,
      TotalCount = totalCount,
      PageNumber = pageNumber,
      PageSize = pageSize
    };
  }

  public async Task<PadiglioneDto?> GetByIdAsync(Guid id)
  {
    var padiglione = await _context.Padiglioni
        .FirstOrDefaultAsync(p => p.Id == id);

    if (padiglione == null)
      return null;

    return new PadiglioneDto
    {
      Id = padiglione.Id,
      Nome = padiglione.Nome,
      Area = padiglione.Area,
      PoweredBy = padiglione.PoweredBy,
      Descrizione = padiglione.Descrizione,
      ImageUrl = padiglione.ImageUrl,
      Tags = JsonHelper.ParseTags(padiglione.Tags),
    };
  }

  public async Task<ApiResponse<PadiglioneDto>> CreateAsync(CreatePadiglioneDto dto, string userId)
  {
    try
    {
      string? imageUrl = null;
      if (dto.Immagine != null)
      {
        imageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "padiglioni");
      }

      var padiglione = new Padiglione
      {
        Nome = dto.Nome,
        Area = dto.Area,
        PoweredBy = dto.PoweredBy,
        Descrizione = dto.Descrizione,
        ImageUrl = imageUrl,
        Tags = JsonHelper.SerializeTags(dto.Tags),
        CreatedBy = userId
      };

      _context.Padiglioni.Add(padiglione);
      await _context.SaveChangesAsync();

      _logger.LogInformation("Padiglione {Id} created by {User}", padiglione.Id, userId);

      return new ApiResponse<PadiglioneDto>
      {
        Success = true,
        Data = await GetByIdAsync(padiglione.Id),
        Message = "Padiglione creato con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error creating padiglione");
      return new ApiResponse<PadiglioneDto>
      {
        Success = false,
        Message = "Errore durante la creazione del padiglione"
      };
    }
  }

  public async Task<ApiResponse<PadiglioneDto>> UpdateAsync(Guid id, UpdatePadiglioneDto dto, string userId)
  {
    try
    {
      var padiglione = await _context.Padiglioni.FindAsync(id);

      if (padiglione == null)
      {
        return new ApiResponse<PadiglioneDto>
        {
          Success = false,
          Message = "Padiglione non trovato"
        };
      }

      if (!string.IsNullOrEmpty(padiglione.ImageUrl))
      {
        await _fileStorage.DeleteFileAsync(padiglione.ImageUrl);
      }

      if (dto.Immagine != null)
        padiglione.ImageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "padiglioni");
      else
        padiglione.ImageUrl = null;


      padiglione.Nome = dto.Nome;
      padiglione.Area = dto.Area;
      padiglione.PoweredBy = dto.PoweredBy;
      padiglione.Descrizione = dto.Descrizione;
      padiglione.Tags = JsonHelper.SerializeTags(dto.Tags);
      padiglione.UpdatedBy = userId;

      await _context.SaveChangesAsync();

      _logger.LogInformation("Padiglione {Id} updated by {User}", id, userId);

      return new ApiResponse<PadiglioneDto>
      {
        Success = true,
        Data = await GetByIdAsync(id),
        Message = "Padiglione aggiornato con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error updating padiglione {Id}", id);
      return new ApiResponse<PadiglioneDto>
      {
        Success = false,
        Message = "Errore durante l'aggiornamento del padiglione"
      };
    }
  }


}