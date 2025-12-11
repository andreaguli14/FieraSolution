using Fiera.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface IStandService
  {
    Task<PagedResult<StandDto>> GetAllAsync(int pageNumber, int pageSize, Guid? padiglioneId, Guid? settoreId);
    Task<StandDto?> GetByIdAsync(Guid id);
    Task<ApiResponse<StandDto>> CreateAsync(CreateStandDto dto, string userId);
    Task<ApiResponse<StandDto>> UpdateAsync(Guid id, UpdateStandDto dto, string userId);
  }
}
