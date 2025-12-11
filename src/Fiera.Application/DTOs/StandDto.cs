using Fiera.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.DTOs
{
  public record CreateStandDto
  {
    public string Nome { get; init; } = string.Empty;
    public string Dimensioni { get; init; } = string.Empty;
    public string? AssegnatoA { get; init; }
    public string? Descrizione { get; init; }
    public IFormFile? Immagine { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsHomepage { get; init; } = false;
    public Guid PadiglioneId { get; init; }
    public Guid SettoreId { get; init; }
    public Stato? Stato { get; init; }

  }

  public record UpdateStandDto
  {
    public string Nome { get; init; } = string.Empty;
    public string Dimensioni { get; init; } = string.Empty;
    public string? AssegnatoA { get; init; }
    public string? Descrizione { get; init; }
    public IFormFile? Immagine { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsHomepage { get; init; } = false;
    public Guid PadiglioneId { get; init; }
    public Guid SettoreId { get; init; }
    public Stato? Stato { get; init; }
  }

  public record StandDto
  {
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Dimensioni { get; init; } = string.Empty;
    public string? AssegnatoA { get; init; }
    public string? Descrizione { get; init; }
    public string? ImageUrl { get; init; }
    public List<string> Tags { get; init; } = new();
    public bool IsHomepage { get; init; }
    public Stato Stato { get; init; }
    public Guid PadiglioneId { get; init; }
    public string PadiglioneNome { get; init; } = string.Empty;
    public Guid SettoreId { get; init; }
    public string SettoreNome { get; init; } = string.Empty;
  }
}
