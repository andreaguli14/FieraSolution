using Fiera.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface ISettoreService
  {
    Task<PagedResult<SettoreDto>> GetAllAsync(int pageNumber, int pageSize, string? search);
    Task<SettoreDto?> GetByIdAsync(Guid id);
    Task<ApiResponse<SettoreDto>> CreateAsync(CreateSettoreDto dto, string userId);
    Task<ApiResponse<SettoreDto>> UpdateAsync(Guid id, UpdateSettoreDto dto, string userId);
  }
}
