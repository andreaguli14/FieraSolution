using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Fiera.Domain.Enums;
using Hangfire;
using Hangfire.Server;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Fiera.Infrastructure.BackgroundJobs.Jobs
{
  public class DeleteJob
  {
    private readonly IDeleteService _deleteService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<DeleteJob> _logger;

    public DeleteJob(
        IDeleteService deleteService,
        IApplicationDbContext context,
        ILogger<DeleteJob> logger)
    {
      _deleteService = deleteService;
      _context = context;
      _logger = logger;
    }

    [AutomaticRetry(Attempts = 3)]
    [JobDisplayName("Elimina Padiglione {0}")]
    public async Task DeletePadiglioneAsync(Guid id, string userId, PerformContext? context = null)
    {
      var jobId = context?.BackgroundJob?.Id ?? "unknown";
      _logger.LogInformation("Starting background job {JobId} for Padiglione {Id}", jobId, id);

      var deleteJobEntity = new Fiera.Domain.Entities.DeleteJob
      {
        Id = Guid.NewGuid(),
        EntityType = "Padiglione",
        EntityId = id,
        RequestedBy = userId,
        RequestedAt = DateTime.UtcNow,
        HangfireJobId = jobId,
        Status = JobStatus.Processing
      };
      _context.DeleteJobs.Add(deleteJobEntity);
      await _context.SaveChangesAsync();

      try
      {
        await _deleteService.DeletePadiglioneAsync(id, userId);

        deleteJobEntity.Status = JobStatus.Completed;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;

        var padiglione = await _context.Padiglioni
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
        deleteJobEntity.EntityName = padiglione?.Nome;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Job {JobId} completed successfully", jobId);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error in job {JobId}", jobId);

        deleteJobEntity.Status = JobStatus.Failed;
        deleteJobEntity.ErrorMessage = ex.Message;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        throw; 
      }
    }

    [AutomaticRetry(Attempts = 3)]
    [JobDisplayName("Elimina Settore {0}")]
    public async Task DeleteSettoreAsync(Guid id, string userId, PerformContext? context = null)
    {
      var jobId = context?.BackgroundJob?.Id ?? "unknown";
      _logger.LogInformation("Starting background job {JobId} for Settore {Id}", jobId, id);
      
      var deleteJobEntity = new Fiera.Domain.Entities.DeleteJob
      {
        Id = Guid.NewGuid(),
        EntityType = "Settore",
        EntityId = id,
        RequestedBy = userId,
        RequestedAt = DateTime.UtcNow,
        HangfireJobId = jobId,
        Status = JobStatus.Processing
      };
      _context.DeleteJobs.Add(deleteJobEntity);
      await _context.SaveChangesAsync();

      try
      {
        await _deleteService.DeleteSettoreAsync(id, userId);

        deleteJobEntity.Status = JobStatus.Completed;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;

        var settore = await _context.Settori
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
        deleteJobEntity.EntityName = settore?.Nome;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Job {JobId} completed successfully", jobId);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error in job {JobId}", jobId);

        deleteJobEntity.Status = JobStatus.Failed;
        deleteJobEntity.ErrorMessage = ex.Message;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;
        throw;
      }
    }

    [AutomaticRetry(Attempts = 3)]
    [JobDisplayName("Elimina Categoria {0}")]
    public async Task DeleteCategoriaAsync(Guid id, string userId, PerformContext? context = null)
    {
      var jobId = context?.BackgroundJob?.Id ?? "unknown";
      _logger.LogInformation("Starting background job {JobId} for Categoria {Id}", jobId, id);
     
      var deleteJobEntity = new Fiera.Domain.Entities.DeleteJob
      {
        Id = Guid.NewGuid(),
        EntityType = "Categoria",
        EntityId = id,
        RequestedBy = userId,
        RequestedAt = DateTime.UtcNow,
        HangfireJobId = jobId,
        Status = JobStatus.Processing
      };
      _context.DeleteJobs.Add(deleteJobEntity);
      await _context.SaveChangesAsync();
      try
      {
        await _deleteService.DeleteCategoriaAsync(id, userId);

        deleteJobEntity.Status = JobStatus.Completed;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;

        var categoria = await _context.CategorieMerceologiche
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
        deleteJobEntity.EntityName = categoria?.Nome;


        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Job {JobId} completed successfully", jobId);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error in job {JobId}", jobId);

        deleteJobEntity.Status = JobStatus.Failed;
        deleteJobEntity.ErrorMessage = ex.Message;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;

        throw;
      }
    }

    [AutomaticRetry(Attempts = 3)]
    [JobDisplayName("Elimina Settore {0}")]

    public async Task DeleteStandAsync(Guid id, string userId, PerformContext? context = null)
    {
      var jobId = context?.BackgroundJob?.Id ?? "unknown";
      _logger.LogInformation("Starting background job {JobId} for Stand {Id}", jobId, id);
      
      var deleteJobEntity = new Fiera.Domain.Entities.DeleteJob
      {
        Id = Guid.NewGuid(),
        EntityType = "Stand",
        EntityId = id,
        RequestedBy = userId,
        RequestedAt = DateTime.UtcNow,
        HangfireJobId = jobId,
        Status = JobStatus.Processing
      };
      _context.DeleteJobs.Add(deleteJobEntity);
      await _context.SaveChangesAsync();

      try
      {
        await _deleteService.DeleteStandAsync(id, userId);

        deleteJobEntity.Status = JobStatus.Completed;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;

        var stand = await _context.Stands
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
        deleteJobEntity.EntityName = stand?.Nome;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Job {JobId} completed successfully", jobId);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error in job {JobId}", jobId);

        deleteJobEntity.Status = JobStatus.Failed;
        deleteJobEntity.ErrorMessage = ex.Message;
        deleteJobEntity.CompletedAt = DateTime.UtcNow;
        throw;
      }
    }
  }
}
