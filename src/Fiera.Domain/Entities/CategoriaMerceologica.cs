using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Domain.Entities
{
  public class CategoriaMerceologica : BaseEntity
  {
    public string Nome { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsHomepage { get; set; }
    public string? Descrizione { get; set; }
    public string? Tags { get; set; }

  }
}
