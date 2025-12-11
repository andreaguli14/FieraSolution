using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.DTOs
{
  public record FaceDetectionRequest
  {
    public IFormFile Image { get; init; } = null!;
  }

  public record FaceDetectionResult
  {
    public bool FaceDetected { get; init; }
    public int NumberOfFaces { get; init; }
    public List<FaceCoordinate> Faces { get; init; } = new();
    public string Message { get; init; } = string.Empty;
  }

  public record FaceCoordinate
  {
    public int X { get; init; }
    public int Y { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
  }
}
