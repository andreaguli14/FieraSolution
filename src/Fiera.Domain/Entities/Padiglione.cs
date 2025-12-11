using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Domain.Entities
{
  public class Padiglione : BaseEntity
  {
    public string Nome { get; set; } = string.Empty;
    public string? Area { get; set; }
    public string? PoweredBy { get; set; }
    public string? Descrizione { get; set; } 
    public string? ImageUrl { get; set; }
    public string? Tags { get; set; }
    public ICollection<Stand> Stands { get; set; } = new List<Stand>();
  }
}
