using Fiera.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.DTOs
{
  public record CreateSettoreDto
  {
    public string Nome { get; init; } = string.Empty;
    public TipologiaSettore Tipologia { get; init; }
    public string? DescrizioneBreve { get; init; }
    public IFormFile? Immagine { get; init; }
    public Stato? Stato { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsHomepage { get; init; } = false;
  }

  public record UpdateSettoreDto
  {
    public string Nome { get; init; } = string.Empty;
    public TipologiaSettore Tipologia { get; init; }
    public string? DescrizioneBreve { get; init; }
    public IFormFile? Immagine { get; init; }
    public Stato? Stato { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsHomepage { get; init; } = false;
  }

  public record SettoreDto
  {
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public TipologiaSettore Tipologia { get; init; }
    public string? DescrizioneBreve { get; init; }
    public string? ImageUrl { get; init; }
    public bool IsHomepage { get; init; }
    public Stato Stato { get; init; }
    public List<string> Tags { get; init; } = new();
    public int NumeroStands { get; init; }
    public string? UltimaModifica { get; init; }
    public string? UtenteModifica { get; init; }
  }
}

