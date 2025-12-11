using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiera.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize]
  public class SettoriController : ControllerBase
  {
    private readonly ISettoreService _service;
    private readonly ILogger<SettoriController> _logger;
    private readonly IBackgroundJobScheduler _jobScheduler;

    public SettoriController(
        ISettoreService service,
        ILogger<SettoriController> logger,
        IBackgroundJobScheduler jobScheduler)
    {
      _service = service;
      _logger = logger;
      _jobScheduler = jobScheduler;
    }

    /// <summary>
    /// Ottiene tutti i settori con paginazione e filtri
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<SettoreDto>), 200)]
    public async Task<ActionResult<PagedResult<SettoreDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
      _logger.LogInformation("Getting settori - Page: {Page}, Size: {Size}", pageNumber, pageSize);

      var result = await _service.GetAllAsync(pageNumber, pageSize, search);
      return Ok(result);
    }

    /// <summary>
    /// Ottiene un settore per ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SettoreDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<SettoreDto>> GetById(Guid id)
    {
      _logger.LogInformation("Getting settore {Id}", id);

      var result = await _service.GetByIdAsync(id);

      if (result == null)
      {
        return NotFound(new { Message = "Settore non trovato" });
      }

      return Ok(result);
    }

    /// <summary>
    /// Crea un nuovo settore
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SettoreDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<SettoreDto>> Create([FromForm] CreateSettoreDto dto)
    {
      _logger.LogInformation("Creating new settore: {Nome}", dto.Nome);

      var result = await _service.CreateAsync(dto, User.Identity!.Name!);

      if (!result.Success)
      {
        return BadRequest(result);
      }

      return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Aggiorna un settore esistente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SettoreDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]

    public async Task<ActionResult<SettoreDto>> Update(Guid id, [FromForm] UpdateSettoreDto dto)
    {
      _logger.LogInformation("Updating settore {Id}", id);

      var result = await _service.UpdateAsync(id, dto, User.Identity!.Name!);

      if (!result.Success)
      {
        if (result.Message?.Contains("non trovato") == true)
        {
          return NotFound(result);
        }
        return BadRequest(result);
      }

      return Ok(result.Data);
    }

    /// <summary>
    /// Elimina un settore (solo Admin) - Soft delete via Hangfire
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DeleteResponse), 202)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]

    public async Task<ActionResult<DeleteResponse>> Delete(Guid id)
    {
      _logger.LogInformation("Delete request for settore {Id} by {User}", id, User.Identity!.Name);

      var settore = await _service.GetByIdAsync(id);
      if (settore == null)
      {
        return NotFound(new { Message = "Settore non trovato" });
      }

      var jobId = _jobScheduler.ScheduleDeleteSettore(id, User.Identity!.Name!);

      _logger.LogInformation("Delete job {JobId} scheduled for settore {Id}", jobId, id);

      return Accepted(new DeleteResponse
      {
        Success = true,
        Message = "Eliminazione schedulata con successo",
        JobId = jobId
      });
    }
  }
}
