using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.DTOs
{
  public record PagedResult<T>
  {
    public List<T> Items { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
  }

  public record ApiResponse<T>
  {
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public List<string>? Errors { get; init; }
  }

  public record DeleteResponse
  {
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public string JobId { get; init; } = string.Empty;
  }
}
