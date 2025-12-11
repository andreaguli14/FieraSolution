using Fiera.Application.Interfaces;
using Fiera.Infrastructure.BackgroundJobs.Jobs;
using Hangfire;

namespace Fiera.Infrastructure.BackgroundJobs
{
  public class HangfireJobScheduler : IBackgroundJobScheduler
  {
    private readonly IBackgroundJobClient _backgroundJobClient;

    public HangfireJobScheduler(IBackgroundJobClient backgroundJobClient)
    {
      _backgroundJobClient = backgroundJobClient;
    }

    public string ScheduleDeletePadiglione(Guid id, string userId)
    {
      return _backgroundJobClient.Enqueue<DeleteJob>(
          job => job.DeletePadiglioneAsync(id, userId, null));
    }

    public string ScheduleDeleteSettore(Guid id, string userId)
    {
      return _backgroundJobClient.Enqueue<DeleteJob>(
          job => job.DeleteSettoreAsync(id, userId, null));
    }

    public string ScheduleDeleteCategoria(Guid id, string userId)
    {
      return _backgroundJobClient.Enqueue<DeleteJob>(
          job => job.DeleteCategoriaAsync(id, userId, null));
    }

    public string ScheduleDeleteStand(Guid id, string userId)
    {
      return _backgroundJobClient.Enqueue<DeleteJob>(
          job => job.DeleteStandAsync(id, userId, null));
    }
  }
}