using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Fiera.Application.Interfaces;

namespace Fiera.Application.Services;

public class FileStorageService : IFileStorageService
{
  private readonly ILogger<FileStorageService> _logger;
  private readonly IConfiguration _configuration;  
  private readonly string _uploadPath;
  private readonly long _maxFileSizeBytes;
  private readonly string[] _allowedExtensions;

  public FileStorageService(
      ILogger<FileStorageService> logger,
      IConfiguration configuration)  
  {
    _logger = logger;
    _configuration = configuration; 

    _uploadPath = _configuration["FileStorage:UploadPath"] ?? "wwwroot/uploads";

    var maxSizeMB = _configuration["FileStorage:MaxFileSizeMB"];
    _maxFileSizeBytes = string.IsNullOrEmpty(maxSizeMB)
        ? 5 * 1024 * 1024
        : long.Parse(maxSizeMB) * 1024 * 1024;

    _allowedExtensions = _configuration.GetSection("FileStorage:AllowedExtensions")
        .Get<string[]>() ?? new[] { ".jpg", ".jpeg", ".png", ".gif" };

    if (!Directory.Exists(_uploadPath))
    {
      Directory.CreateDirectory(_uploadPath);
    }
  }

  public async Task<string> SaveFileAsync(IFormFile file, string folder)
  {
    try
    {
      if (file == null || file.Length == 0)
      {
        throw new ArgumentException("File non valido");
      }

      if (file.Length > _maxFileSizeBytes)
      {
        throw new ArgumentException(
            $"File troppo grande. Dimensione massima: {_maxFileSizeBytes / 1024 / 1024}MB");
      }

      var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
      if (!_allowedExtensions.Contains(extension))
      {
        throw new ArgumentException(
            $"Estensione non permessa. Estensioni consentite: {string.Join(", ", _allowedExtensions)}");
      }

      var fileName = $"{Guid.NewGuid()}{extension}";

      var folderPath = Path.Combine(_uploadPath, folder);
      if (!Directory.Exists(folderPath))
      {
        Directory.CreateDirectory(folderPath);
      }

      var filePath = Path.Combine(folderPath, fileName);

      using (var stream = new FileStream(filePath, FileMode.Create))
      {
        await file.CopyToAsync(stream);
      }

      _logger.LogInformation("File saved: {FilePath}", filePath);

      return $"{folder}/{fileName}";
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error saving file {FileName}", file?.FileName);
      throw;
    }
  }

  public async Task DeleteFileAsync(string filePath)
  {
    try
    {
      if (string.IsNullOrEmpty(filePath))
        return;

      var fullPath = Path.Combine(_uploadPath, filePath);

      if (File.Exists(fullPath))
      {
        File.Delete(fullPath);
        _logger.LogInformation("File deleted: {FilePath}", fullPath);
      }

      await Task.CompletedTask;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error deleting file {FilePath}", filePath);
    }
  }


}