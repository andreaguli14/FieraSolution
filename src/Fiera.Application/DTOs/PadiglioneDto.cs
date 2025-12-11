using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.DTOs
{
  public record CreatePadiglioneDto
  {
    public string Nome { get; init; } = string.Empty;
    public string? Area { get; init; }
    public string? PoweredBy { get; init; }
    public string? Descrizione { get; init; }
    public IFormFile? Immagine { get; init; }
    public List<string>? Tags { get; init; }
  }

  public record UpdatePadiglioneDto
  {
    public string Nome { get; init; } = string.Empty;
    public string? Area { get; init; }
    public string? PoweredBy { get; init; }
    public string? Descrizione { get; init; }
    public IFormFile? Immagine { get; init; }
    public List<string>? Tags { get; init; }
  }

  public record PadiglioneDto
  {
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string? Area { get; init; }
    public string? PoweredBy { get; init; }
    public string? Descrizione { get; init; }
    public string? ImageUrl { get; init; }
    public List<string> Tags { get; init; } = new();
  }
}
