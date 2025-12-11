using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fiera.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class FaceDetectionController : ControllerBase
  {
    private readonly IFaceDetectionService _faceDetectionService;
    private readonly ILogger<FaceDetectionController> _logger;

    public FaceDetectionController(
        IFaceDetectionService faceDetectionService,
        ILogger<FaceDetectionController> logger)
    {
      _faceDetectionService = faceDetectionService;
      _logger = logger;
    }

    /// <summary>
    /// Rileva la presenza di volti in un'immagine
    /// </summary>
    [HttpPost("detect")]
    [ProducesResponseType(typeof(FaceDetectionResult), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<FaceDetectionResult>> DetectFace([FromForm] FaceDetectionRequest request)
    {
      if (request.Image == null)
      {
        return BadRequest(new { Message = "Nessun file fornito" });
      }

      _logger.LogInformation("Face detection request for file: {FileName}, Size: {Size} bytes", request.Image.FileName, request.Image.Length);

      var result = await _faceDetectionService.DetectFacesAsync(request.Image);

      return Ok(result);
    }
  }
}
