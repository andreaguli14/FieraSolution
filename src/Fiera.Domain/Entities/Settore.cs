using Fiera.Domain.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Domain.Entities
{
  public class Settore : BaseEntity
  {
    public string Nome { get; set; } = string.Empty;
    public TipologiaSettore Tipologia { get; set; }
    public string? DescrizioneBreve { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsHomepage { get; set; }
    public string? Tags { get; set; }
    public Stato Stato { get; set; }

    public ICollection<Stand> Stands { get; set; } = new List<Stand>();
  }
}
