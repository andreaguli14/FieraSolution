using Emgu.CV.Features2D;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiera.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize]
  public class CategorieController : ControllerBase
  {
    private readonly ICategoriaService _service;
    private readonly ILogger<CategorieController> _logger;
    private readonly IBackgroundJobScheduler _jobScheduler;

    public CategorieController(
        ICategoriaService service,
        ILogger<CategorieController> logger,
        IBackgroundJobScheduler jobScheduler)
    {
      _service = service;
      _logger = logger;
      _jobScheduler = jobScheduler;
    }

    /// <summary>
    /// Ottiene tutte le categorie merceologiche con paginazione e filtri
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<CategoriaDto>), 200)]
    public async Task<ActionResult<PagedResult<CategoriaDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
      _logger.LogInformation("Getting categorie - Page: {Page}, Size: {Size}", pageNumber, pageSize);

      var result = await _service.GetAllAsync(pageNumber, pageSize, search);
      return Ok(result);
    }

    /// <summary>
    /// Ottiene una categoria per ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CategoriaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<CategoriaDto>> GetById(Guid id)
    {
      _logger.LogInformation("Getting categoria {Id}", id);

      var result = await _service.GetByIdAsync(id);

      if (result == null)
      {
        return NotFound(new { Message = "Categoria non trovata" });
      }

      return Ok(result);
    }

    /// <summary>
    /// Crea una nuova categoria
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CategoriaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<CategoriaDto>> Create([FromForm] CreateCategoriaDto dto)
    {
      _logger.LogInformation("Creating new categoria: {Nome}", dto.Nome);

      var result = await _service.CreateAsync(dto, User.Identity!.Name!);

      if (!result.Success)
      {
        return BadRequest(result);
      }

      return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Aggiorna una categoria esistente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CategoriaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]

    public async Task<ActionResult<CategoriaDto>> Update(Guid id, [FromForm] UpdateCategoriaDto dto)
    {
      _logger.LogInformation("Updating categoria {Id}", id);

      var result = await _service.UpdateAsync(id, dto, User.Identity!.Name!);

      if (!result.Success)
      {
        if (result.Message?.Contains("non trovata") == true)
        {
          return NotFound(result);
        }
        return BadRequest(result);
      }

      return Ok(result.Data);
    }

    /// <summary>
    /// Elimina una categoria (solo Admin) - Soft delete via Hangfire
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DeleteResponse), 202)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]

    public async Task<ActionResult<DeleteResponse>> Delete(Guid id)
    {
      _logger.LogInformation("Delete request for categoria {Id} by {User}",id, User.Identity!.Name);

      var categoria = await _service.GetByIdAsync(id);
      if (categoria == null)
      {
        return NotFound(new { Message = "Categoria non trovata" });
      }

      var jobId = _jobScheduler.ScheduleDeleteCategoria(id, User.Identity!.Name!);

      _logger.LogInformation("Delete job {JobId} scheduled for categoria {Id}", jobId, id);

      return Accepted(new DeleteResponse
      {
        Success = true,
        Message = "Eliminazione schedulata con successo",
        JobId = jobId
      });
    }
  }
}
