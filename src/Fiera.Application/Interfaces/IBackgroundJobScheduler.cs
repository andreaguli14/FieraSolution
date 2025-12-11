using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface IBackgroundJobScheduler
  {
    string ScheduleDeletePadiglione(Guid id, string userId);
    string ScheduleDeleteSettore(Guid id, string userId);
    string ScheduleDeleteCategoria(Guid id, string userId);
    string ScheduleDeleteStand(Guid id, string userId);
  }
}
