


namespace Fiera.Application.Interfaces
{
  public interface IDeleteService
  {
    Task DeletePadiglioneAsync(Guid id, string userId);

    Task DeleteSettoreAsync(Guid id, string userId);

    Task DeleteCategoriaAsync(Guid id, string userId);

    Task DeleteStandAsync(Guid id, string userId);
  }
}
