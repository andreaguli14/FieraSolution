using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiera.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PadiglioniController : ControllerBase
{
  private readonly IPadiglioneService _service;
  private readonly ILogger<PadiglioniController> _logger;
  private readonly IBackgroundJobScheduler _jobScheduler;

  public PadiglioniController(
      IPadiglioneService service,
      ILogger<PadiglioniController> logger,
      IBackgroundJobScheduler jobScheduler)
  {
    _service = service;
    _logger = logger;
    _jobScheduler = jobScheduler;
  }

  /// <summary>
  /// Ottiene tutti i padiglioni con paginazione e filtri
  /// </summary>
  [HttpGet]
  [ProducesResponseType(typeof(PagedResult<PadiglioneDto>), 200)]
  public async Task<ActionResult<PagedResult<PadiglioneDto>>> GetAll(
      [FromQuery] int pageNumber = 1,
      [FromQuery] int pageSize = 10,
      [FromQuery] string? search = null)
  {
    _logger.LogInformation("Getting padiglioni - Page: {Page}, Size: {Size}", pageNumber, pageSize);

    var result = await _service.GetAllAsync(pageNumber, pageSize, search);
    return Ok(result);
  }

  /// <summary>
  /// Ottiene un padiglione per ID
  /// </summary>
  [HttpGet("{id}")]
  [ProducesResponseType(typeof(PadiglioneDto), 200)]
  [ProducesResponseType(404)]
  public async Task<ActionResult<PadiglioneDto>> GetById(Guid id)
  {
    _logger.LogInformation("Getting padiglione {Id}", id);

    var result = await _service.GetByIdAsync(id);

    if (result == null)
    {
      return NotFound(new { Message = "Padiglione non trovato" });
    }

    return Ok(result);
  }

  /// <summary>
  /// Crea un nuovo padiglione
  /// </summary>
  [HttpPost]
  [ProducesResponseType(typeof(PadiglioneDto), 201)]
  [ProducesResponseType(400)]
  public async Task<ActionResult<PadiglioneDto>> Create([FromForm] CreatePadiglioneDto dto)
  {
    _logger.LogInformation("Creating new padiglione: {Nome}", dto.Nome);

    var result = await _service.CreateAsync(dto, User.Identity!.Name!);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return CreatedAtAction(
        nameof(GetById),
        new { id = result.Data!.Id },
        result.Data);
  }

  /// <summary>
  /// Aggiorna un padiglione esistente
  /// </summary>
  [HttpPut("{id}")]
  [ProducesResponseType(typeof(PadiglioneDto), 200)]
  [ProducesResponseType(404)]
  [ProducesResponseType(400)]
  public async Task<ActionResult<PadiglioneDto>> Update(
      Guid id,
      [FromForm] UpdatePadiglioneDto dto)
  {
    _logger.LogInformation("Updating padiglione {Id}", id);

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
  /// Elimina un padiglione (solo Admin) - Soft delete via Hangfire
  /// </summary>
  [HttpDelete("{id}")]
  [Authorize(Roles = "Admin")]
  [ProducesResponseType(typeof(DeleteResponse), 202)]
  [ProducesResponseType(404)]
  [ProducesResponseType(403)]
  public async Task<ActionResult<DeleteResponse>> Delete(Guid id)
  {
    _logger.LogInformation("Delete request for padiglione {Id} by {User}", id, User.Identity!.Name);

    var padiglione = await _service.GetByIdAsync(id);
    if (padiglione == null)
    {
      return NotFound(new { Message = "Padiglione non trovato" });
    }

    var jobId = _jobScheduler.ScheduleDeletePadiglione(id, User.Identity!.Name!);


    _logger.LogInformation("Delete job {JobId} scheduled for padiglione {Id}", jobId, id);

    return Accepted(new DeleteResponse
    {
      Success = true,
      Message = "Eliminazione schedulata con successo",
      JobId = jobId
    });
  }

}

