using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.DTOs
{
  public record CreateCategoriaDto
  {
    public string Nome { get; init; } = string.Empty;
    public string? Descrizione { get; init; }
    public IFormFile? Immagine { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsHomepage { get; init; } = false;
  }

  public record UpdateCategoriaDto
  {
    public string Nome { get; init; } = string.Empty;
    public string? Descrizione { get; init; }
    public IFormFile? Immagine { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsHomepage { get; init; } = false;

  }

  public record CategoriaDto
  {
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string? Descrizione { get; init; }
    public string? ImageUrl { get; init; }
    public List<string> Tags { get; init; } = new();
    public bool IsHomepage { get; init; }
  }
}
