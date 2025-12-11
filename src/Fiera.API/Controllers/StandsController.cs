using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiera.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize]
  public class StandsController : ControllerBase
  {
    private readonly IStandService _service;
    private readonly ILogger<StandsController> _logger;
    private readonly IBackgroundJobScheduler _jobScheduler;

    public StandsController(
        IStandService service,
        ILogger<StandsController> logger,
        IBackgroundJobScheduler jobScheduler)
    {
      _service = service;
      _logger = logger;
      _jobScheduler = jobScheduler;
    }

    /// <summary>
    /// Ottiene tutti gli stand con paginazione e filtri
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<StandDto>), 200)]
    public async Task<ActionResult<PagedResult<StandDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? padiglioneId = null,
        [FromQuery] Guid? settoreId = null)
    {
      _logger.LogInformation("Getting stands - Page: {Page}, Size: {Size}", pageNumber, pageSize);

      var result = await _service.GetAllAsync(pageNumber, pageSize, padiglioneId, settoreId);
      return Ok(result);
    }

    /// <summary>
    /// Ottiene uno stand per ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(StandDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<StandDto>> GetById(Guid id)
    {
      _logger.LogInformation("Getting stand {Id}", id);

      var result = await _service.GetByIdAsync(id);

      if (result == null)
      {
        return NotFound(new { Message = "Stand non trovato" });
      }

      return Ok(result);
    }

    /// <summary>
    /// Crea un nuovo stand
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(StandDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<StandDto>> Create([FromForm] CreateStandDto dto)
    {
      _logger.LogInformation("Creating new stand: {Nome}", dto.Nome);

      var result = await _service.CreateAsync(dto, User.Identity!.Name!);

      if (!result.Success)
      {
        return BadRequest(result);
      }

      return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Aggiorna uno stand esistente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(StandDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]

    public async Task<ActionResult<StandDto>> Update(Guid id, [FromForm] UpdateStandDto dto)
    {
      _logger.LogInformation("Updating stand {Id}", id);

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
    /// Elimina uno stand (solo Admin) - Soft delete via Hangfire
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DeleteResponse), 202)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]

    public async Task<ActionResult<DeleteResponse>> Delete(Guid id)
    {
      _logger.LogInformation("Delete request for stand {Id} by {User}", id, User.Identity!.Name);

      var stand = await _service.GetByIdAsync(id);
      if (stand == null)
      {
        return NotFound(new { Message = "Stand non trovato" });
      }

      var jobId = _jobScheduler.ScheduleDeleteStand(id, User.Identity!.Name!);

      _logger.LogInformation("Delete job {JobId} scheduled for stand {Id}", jobId, id);

      return Accepted(new DeleteResponse
      {
        Success = true,
        Message = "Eliminazione schedulata con successo",
        JobId = jobId
      });
    }
  }
}
