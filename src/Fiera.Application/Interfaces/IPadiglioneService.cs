using Fiera.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface IPadiglioneService
  {
    Task<PagedResult<PadiglioneDto>> GetAllAsync(int pageNumber, int pageSize, string? search);
    Task<PadiglioneDto?> GetByIdAsync(Guid id);
    Task<ApiResponse<PadiglioneDto>> CreateAsync(CreatePadiglioneDto dto, string userId);
    Task<ApiResponse<PadiglioneDto>> UpdateAsync(Guid id, UpdatePadiglioneDto dto, string userId);
  }
}
