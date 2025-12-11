using Fiera.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Domain.Entities
{
  public class Stand : BaseEntity
  {
    public string Nome { get; set; } = string.Empty;
    public string Dimensioni { get; set; } = string.Empty; 
    public string? AssegnatoA { get; set; }
    public string? ImageUrl { get; set; }
    public string? Descrizione { get; set; } 
    public string? Tags { get; set; }
    public bool IsHomepage { get; set; }
    public Stato Stato { get; set; }

    public Guid PadiglioneId { get; set; }
    public Padiglione Padiglione { get; set; } = null!;

    public Guid SettoreId { get; set; }
    public Settore Settore { get; set; } = null!;

  }
}
