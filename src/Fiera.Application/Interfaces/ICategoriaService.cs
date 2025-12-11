using Fiera.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface ICategoriaService
  {
    Task<PagedResult<CategoriaDto>> GetAllAsync(int pageNumber, int pageSize, string? search);
    Task<CategoriaDto?> GetByIdAsync(Guid id);
    Task<ApiResponse<CategoriaDto>> CreateAsync(CreateCategoriaDto dto, string userId);
    Task<ApiResponse<CategoriaDto>> UpdateAsync(Guid id, UpdateCategoriaDto dto, string userId);
  }
}
