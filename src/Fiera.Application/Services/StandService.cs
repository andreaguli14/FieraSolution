using Fiera.Application.Common.Helpers;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Fiera.Domain.Entities;
using Fiera.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Fiera.Application.Services
{
  public class StandService : IStandService
  {
    private readonly IApplicationDbContext _context;
    private readonly ILogger<StandService> _logger;
    private readonly IFileStorageService _fileStorage;

    public StandService(
        IApplicationDbContext context,
        ILogger<StandService> logger,
        IFileStorageService fileStorage)
    {
      _context = context;
      _logger = logger;
      _fileStorage = fileStorage;
    }

    public async Task<PagedResult<StandDto>> GetAllAsync(
        int pageNumber,
        int pageSize,
        Guid? padiglioneId,
        Guid? settoreId)
    {
      var query = _context.Stands
          .Include(s => s.Padiglione)
          .Include(s => s.Settore)
          .AsQueryable();

      if (padiglioneId.HasValue)
        query = query.Where(s => s.PadiglioneId == padiglioneId.Value);

      if (settoreId.HasValue)
        query = query.Where(s => s.SettoreId == settoreId.Value);


      var totalCount = await query.CountAsync();

      var stands = await query
          .OrderByDescending(s => s.CreatedAt)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .Select(s => new StandDto
          {
            Id = s.Id,
            Nome = s.Nome,
            Dimensioni = s.Dimensioni,
            AssegnatoA = s.AssegnatoA,
            Descrizione = s.Descrizione,
            ImageUrl = s.ImageUrl,
            Tags = JsonHelper.ParseTags(s.Tags),
            IsHomepage = s.IsHomepage,
            Stato = s.Stato,
            PadiglioneId = s.PadiglioneId,
            PadiglioneNome = s.Padiglione.Nome,
            SettoreId = s.SettoreId,
            SettoreNome = s.Settore.Nome,
          })
          .ToListAsync();

      return new PagedResult<StandDto>
      {
        Items = stands,
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
      };
    }

    public async Task<StandDto?> GetByIdAsync(Guid id)
    {
      var stand = await _context.Stands
          .Include(s => s.Padiglione)
          .Include(s => s.Settore)
          .FirstOrDefaultAsync(s => s.Id == id);

      if (stand == null) return null;

      return new StandDto
      {
        Id = stand.Id,
        Nome = stand.Nome,
        Dimensioni = stand.Dimensioni,
        AssegnatoA = stand.AssegnatoA,
        Descrizione = stand.Descrizione,
        ImageUrl = stand.ImageUrl,
        Tags = JsonHelper.ParseTags(stand.Tags),
        IsHomepage = stand.IsHomepage,
        Stato = stand.Stato,
        PadiglioneId = stand.PadiglioneId,
        PadiglioneNome = stand.Padiglione.Nome,
        SettoreId = stand.SettoreId,
        SettoreNome = stand.Settore.Nome,
      };
    }

    public async Task<ApiResponse<StandDto>> CreateAsync(CreateStandDto dto, string userId)
    {
      try
      {

        var padiglione = await _context.Padiglioni.FindAsync(dto.PadiglioneId);
        if (padiglione == null)
        {
          return new ApiResponse<StandDto>
          {
            Success = false,
            Message = $"Padiglione con ID {dto.PadiglioneId} non trovato"
          };
        }

        var settore = await _context.Settori.FindAsync(dto.SettoreId);
        if (settore == null)
        {
          return new ApiResponse<StandDto>
          {
            Success = false,
            Message = $"Settore con ID {dto.SettoreId} non trovato"
          };
        }


        string? imageUrl = null;
        if (dto.Immagine != null)
        {
          imageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "stands");
        }

        var stand = new Stand
        {
          Nome = dto.Nome,
          Dimensioni = dto.Dimensioni,
          AssegnatoA = dto.AssegnatoA,
          Descrizione = dto.Descrizione,
          ImageUrl = imageUrl,
          Tags = JsonHelper.SerializeTags(dto.Tags),
          IsHomepage = dto.IsHomepage ?? false,
          PadiglioneId = dto.PadiglioneId,
          SettoreId = dto.SettoreId,
          Stato = dto.Stato ?? Stato.Generato,
          CreatedBy = userId
        };

        _context.Stands.Add(stand);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Stand {Id} created by {User}", stand.Id, userId);

        return new ApiResponse<StandDto>
        {
          Success = true,
          Data = await GetByIdAsync(stand.Id),
          Message = "Stand creato con successo"
        };
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error creating stand");
        return new ApiResponse<StandDto>
        {
          Success = false,
          Message = "Errore durante la creazione dello stand"
        };
      }
    }

    public async Task<ApiResponse<StandDto>> UpdateAsync(Guid id, UpdateStandDto dto, string userId)
    {
      try
      {
        var stand = await _context.Stands.FindAsync(id);
        if (stand == null)
        {
          return new ApiResponse<StandDto>
          {
            Success = false,
            Message = "Stand non trovato"
          };
        }
       
        if (!string.IsNullOrEmpty(stand.ImageUrl))
        {
          await _fileStorage.DeleteFileAsync(stand.ImageUrl);
        }

        if (dto.Immagine != null)
          stand.ImageUrl = await _fileStorage.SaveFileAsync(dto.Immagine, "stands");
        else
          stand.ImageUrl = null;

        stand.Nome = dto.Nome;
        stand.Dimensioni = dto.Dimensioni;
        stand.AssegnatoA = dto.AssegnatoA;
        stand.Descrizione = dto.Descrizione;
        stand.Tags = JsonHelper.SerializeTags(dto.Tags);
        stand.IsHomepage = dto.IsHomepage ?? false;
        stand.PadiglioneId = dto.PadiglioneId;
        stand.SettoreId = dto.SettoreId;
        stand.Stato = dto.Stato ?? Stato.Generato;
        stand.UpdatedBy = userId;

        _logger.LogInformation("Stand {Id} updated by {User}", id, userId);

        await _context.SaveChangesAsync();

        return new ApiResponse<StandDto>
        {
          Success = true,
          Data = await GetByIdAsync(id),
          Message = "Stand aggiornato con successo"
        };
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error updating stand {Id}", id);
        return new ApiResponse<StandDto>
        {
          Success = false,
          Message = "Errore durante l'aggiornamento dello stand"
        };
      }
    }
  }
}
